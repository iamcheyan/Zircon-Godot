# 模块验收报告：Mxx - <模块名称>

- **执行日期**：YYYY-MM-DD
- **执行环境**：ServerCore 端口 `xxxx` / `System.db` MD5 `xxxxxxxx` / GodotClient 分支提交 `<git short sha>` / UI 模式（EI 复古）
- **参与角色**：
  - `QaAlpha`（战士男，Lv.x，地图/坐标）
  - `QaBeta`（道士女，Lv.x，地图/坐标）
  - （按需列 `QaGamma` / `TestHero`）
- **本关结论**：`DONE` / `DONE_WITH_BUGS` / `BLOCKED`
- **五态统计**：`PASS: 0` | `EXPECTED_REJECT: 0` | `KNOWN_LIMIT: 0` | `BUG: 0` | `BLOCKED: 0`

---

## 一、前置搭建记录（若使用了 GM 搭台，必须单列）

| 步骤 | 执行角色 | 命令/操作 | 搭建结果 |
|---|---|---|---|
| — | — | 无（纯普通玩家流程）或填写 GM 搭台明细 | — |

---

## 二、用例执行明细

| 用例 ID | 用例名称 | 参与方 | 状态 | 核心观测（前后数值/坐标/状态 + 持久化核对） | 证据（截图 + 日志关键行） |
|---|---|---|---|---|---|
| `T-01` | 示例用例 | A + B | `PASS` | A 金币 1000→900，B 金币 500→600；双方小退重登后保持 900/600 | `shots/Mxx/T01-A-after.png`, `T01-B-after.png`; server.log L120 |

---

## 三、发现的缺陷（已同步至 `BUGS.md`）

- 无，或列出：`BUG-001`（一句话描述）

---

## 四、已知口径 / 阻塞项 / 明确未测项

- **KNOWN_LIMIT**：...
- **BLOCKED**：...
- **本关明确未做**：...

---

## 五、收尾检查

- [ ] 所有测试角色已回到安全区、关闭面板并正常退出客户端
- [ ] 未修改 `System.db`，未提交无关 WIP 或原始大图
- [ ] 已更新 `goal-list/PROGRESS.md` 与 `goal-list/BUGS.md`
