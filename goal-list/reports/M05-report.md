# M05 hx90 组队与协作验收记录

M05 T-01 组队邀请/权限路径本轮得到部分实机证据，整体仍为 `BLOCKED`。QaDecB 已打开 legacy 组队窗；点击权限热区两次均使客户端收到 `GroupSwitch`，状态切换后恢复，未改变成员关系。QaDecA 通过组队窗添加热区看到输入框并输入 QaDecB，按 Enter 后输入框关闭，但 A 没有 `GroupInvite` 出站日志，B 没有邀请弹窗，ServerCore 没有对应邀请结果。因此邀请发送、拒绝/接受和成员变化仍未验收，不能登记 BUG。公开预检报告 r01 的“权限状态未确认”边界已由本轮补充为“权限包路径可达”。

本轮使用同一 loopback ServerCore、QaDecA/B 普通账号；未使用 GM、未修改数据库。B 端在邀请前保持组队窗口打开，排除了邀请窗未自动打开的已知 UI 行为。

证据截图：`/tmp/qa-r10-a-group.png`、`/tmp/qa-r10-a-group-input-exact.png`、`/tmp/qa-r10-a-group-typed.png`、`/tmp/qa-r10-b-group.png`；客户端日志为 `client-A.log`/`client-B.log`，服务端日志为 `/tmp/zircon-hx90-qa-server-20261206-r10.log`。

## 后续用例

T-01 的邀请接受/拒绝、T-02 组队频道与指令、T-03 血条同步/辅助技能/经验共享、T-04 LFG、T-05 踢人/队长转移/退队均未完成。

## 范围

仅使用 QaDecA/B/C 普通客户端和当前 loopback 服务；未新增服务或重启客户端，未使用 GM，未读取或修改数据库。聊天内容未被读取或公开。
