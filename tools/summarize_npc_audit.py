#!/usr/bin/env python3
"""合并多轮 NPC 巡检结果并汇总（供报告使用）。

用法: python3 tools/summarize_npc_audit.py <results.jsonl> [more.jsonl ...]
输出: 每个 NPC 取最新的有效记录，打印统计 + 错误清单 + Markdown 表格。
--manifest <manifest.json> 提供覆盖分母；加 --pending 输出供续跑的 NPC ID。
"""
from __future__ import annotations

import argparse
import collections
import json
from pathlib import Path


def dialogue_passed(row: dict) -> bool:
    return row.get("clicked") is True and bool(row.get("pages")) and not row.get("errors")


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--manifest", type=Path)
    parser.add_argument("--pending", action="store_true")
    parser.add_argument("results", type=Path, nargs="*")
    args = parser.parse_args()
    if args.pending and args.manifest is None:
        parser.error("--pending requires --manifest")
    ids = None
    if args.manifest is not None:
        manifest = json.loads(args.manifest.read_text(encoding="utf-8"))
        ids = dict.fromkeys(npc["index"] for npc in manifest["npcs"])

    merged: dict[int, dict] = {}
    for path in args.results:
        with path.open(encoding="utf-8") as handle:
            for line in handle:
                if not line.strip():
                    continue
                row = json.loads(line)
                index = row["index"]
                if ids is not None and index not in ids:
                    continue
                # An empty/skipped retry cannot erase an earlier real result.
                # An explicit failure after a pass must still be reconsidered.
                if index not in merged or dialogue_passed(row) or row.get("errors"):
                    merged[index] = row

    pending = [] if ids is None else [i for i in ids if i not in merged or not dialogue_passed(merged[i])]
    if args.pending:
        print(",".join(map(str, pending)))
        return 0

    rows = [merged[k] for k in sorted(merged)]
    ok = [r for r in rows if dialogue_passed(r)]
    err = [r for r in rows if r.get("errors")]
    incomplete = len(rows) - len(ok) - len(err)
    err_kinds = collections.Counter()
    for r in err:
        for e in set(r["errors"]):
            err_kinds[e] += 1

    pages = sum(len(r.get("pages") or []) for r in rows)
    print(f"[summarize] npcs={len(rows)} ok={len(ok)} with_errors={len(err)} "
          f"incomplete={incomplete} pages={pages} avg={pages / max(1, len(rows)):.1f}")
    if ids is not None:
        print(f"[summarize] manifest={len(ids)} pending={len(pending)}")
    print(f"[summarize] error kinds: {dict(err_kinds)}")
    if err:
        print("[summarize] 仍有错误的 NPC：")
        for r in err:
            print(f"   #{r['index']:>3} {r['name']} map={r.get('map')} "
                  f"({r.get('x')},{r.get('y')}) {r['errors']}")
    print("\n| NPC | 名字 | 地图 | 入口页 | 页数 | 对话状态 |")
    print("|---|---|---|---|---|---|")
    for r in rows:
        print(f"| #{r['index']} | {r['name']} | {r.get('map')} | {r.get('entryPage')} | "
              f"{len(r.get('pages') or [])} | {', '.join(sorted(set(r['errors']))) if r.get('errors') else ('通过（已走路径）' if dialogue_passed(r) else '未验证')} |")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
