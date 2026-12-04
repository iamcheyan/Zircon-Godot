# M05 hx90 组队与协作验收记录

## 当前结果（2026-12-05）

M05 T-01 邀请流程预检为 `BLOCKED`。在现有 QaDecA/B 普通客户端上未能辨认组队窗口的邀请控件；未发送邀请、未接受/拒绝或改变队伍成员关系。详见[公开预检报告 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m05-party/2026-12-05-hx90-r01/README.md)。

B 端 `Alt+P` 按键尝试两次以返回初始允许组队设置，但无可核验的屏幕状态；该值是否同步至服务端未确认。此次不计 PASS、EXPECTED_REJECT 或 BUG。

## 后续用例

T-01 关闭允许组队拒绝、主动拒绝邀请及接受组队；T-02 组队频道与指令；T-03 血条同步、辅助技能与经验共享；T-04 LFG；T-05 踢人、队长转移和退队均未完成。

## 范围

仅使用 QaDecA/B/C 普通客户端和当前 loopback 服务；未新增服务或重启客户端，未使用 GM，未读取或修改数据库。聊天内容未被读取或公开。
