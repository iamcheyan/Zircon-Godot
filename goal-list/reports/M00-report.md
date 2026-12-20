# 模块验收报告：M00 - 环境与账号基建

- **执行日期**：2026-12-20
- **执行环境**：本机 Debian 13；隔离 ServerCore loopback `127.0.0.1:17100` / user count `17101`；System.db SHA-256 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`；源码 detached worktree `aee415ae`；PC 默认 EI 复古 UI。
- **参与角色**：`QaAlpha`（战士男）、`QaBeta`（道士女）、`QaGamma`（法师男）、`TestHero`（GM）。报告不记录登录名、密码或密钥。
- **本关结论**：`DONE`
- **五态统计**：`PASS: 5` | `EXPECTED_REJECT: 1` | `KNOWN_LIMIT: 0` | `BUG: 0` | `BLOCKED: 0`

## 一、前置搭建记录

| 步骤 | 执行角色 | 命令/操作 | 搭建结果 |
|---|---|---|---|
| 隔离服 | QA setup | 从已核对 System.db 与 disposable Users.db 建立本轮副本，ServerCore 非 singleplayer 模式绑定 loopback | PASS；CWD、监听端口、配置与数据库均在本轮副本；canonical/System.db 未写入 |
| GM 账号 | QA setup | 在本轮专用 Users.db 中生成全新账号，使用临时受保护环境变量传递凭据，并由同一 ServerCore MirDB 会话提交 Admin 记录 | PASS；重启后真实客户端登录成功，未读取或复用受保护生产凭据 |

## 二、用例执行明细

| 用例 ID | 用例名称 | 参与方 | 状态 | 核心观测（前后数值/坐标/状态 + 持久化核对） | 证据 |
|---|---|---|---|---|---|
| `T-01` | System.db 基线与隔离构建 | 无 | `PASS` | 四处基线保持相同 SHA；ServerCore 0 warning/0 error；GodotClient 6 existing warnings/0 error | 既有 `/workspace/zircon-qa-artifacts/m00-route-20261220/evidence-summary.md`；本轮 `prestart-db-sha256.txt` |
| `T-02` | loopback 隔离服务 | 无 | `PASS` | ServerCore 只监听 `127.0.0.1:17100/17101`；本轮运行目录、配置、日志、Users.db 均为 disposable 副本 | `continuous-route-20261220/listener-proof.txt`、`server-171-safe.log` |
| `T-03` | 三开 Xvfb + openbox 输入/截图隔离 | 无 | `PASS` | `:173/:174/:175` 各运行独立 openbox；截图为 `1280x720`，窗口输入和截图未串台 | `continuous-route-20261220/display-gate.txt`、`xvfb-173/174/175.log`、`openbox-173/174/175.log` |
| `T-04` | 三职业普通账号与角色进入游戏 | A/B/C | `PASS` + `EXPECTED_REJECT` | 既有 M00 真实 EI 注册证据确认三职业普通账号进入比奇县；本轮三名新隔离客户端均真实登录/StartGame 成功，首帧 `missingLibraries=0`、`missingTextures=0`、`emptyImageEntries=0`；普通 `@level 10` 按既有证据被拒绝，记 `EXPECTED_REJECT` | 既有 `m00-route-20261220/shots/M00/`、`evidence-summary.md`；本轮 `client-QaAlpha/Beta/Gamma-logs/client-safe.log` |
| `T-05` | 三端同屏移动与 GM 无害命令 | A/B/C + GM | `PASS` | A 三次 Down 后，B/C 真实 EI 画面在 A 新位置悬停读到 `QaAlpha`；三端日志行数分别从 `469/455/502` 增至 `492/480/525`，均出现对应 ObjectMove/DataObjectLocation；GM `TestHero` 重启后登录，聊天输入 `@gamemaster`，画面显示 `GAMEMASTER deactivated` | `m00-t05-A-before.png`、`m00-t05-A-after-3down.png`、`m00-t05-B-hover-A-before.png`、`m00-t05-B-hover-A-after.png`、`m00-t05-C-hover-A-before.png`、`m00-t05-C-hover-A-after.png`、`gm-command-final.png`、`gm-client-logs-4/client.log`、`server-171-safe.log` |

## 三、发现的缺陷

- 无。

## 四、已知口径 / 阻塞项 / 明确未测项

- **已知环境限制**：本机缺少 LegacyEI 视频和部分 EI UI 资源，客户端使用已记录的灰色/黑底回退素材；没有造成崩溃、登录失败或地图贴图缺失。
- 本轮没有使用 `--singleplayer-dev`，没有连接远程 Debian，也没有触碰 canonical Users.db/System.db。
- M00 下游前置已闭环，开始 M01。

## 五、收尾检查

- [x] GM、A/B/C 均在本轮隔离服内完成真实客户端验证；退出/收尾由连续路线监督器管理
- [x] System.db 未修改；未提交无关 WIP 或原始大图
- [x] 已更新 `goal-list/PROGRESS.md`、`goal-list/BUGS.md`（无新增缺陷）和 `/workspace/zircon-qa-progress.md`
