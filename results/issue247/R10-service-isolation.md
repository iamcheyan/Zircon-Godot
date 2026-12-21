# Issue #247 R10 — service startup and test-data isolation

- UTC: 2026-12-21T08:28:41Z
- Source SHA: `aee415ae3379b0e529937ba469c50dba3d7f8010`
- Status: **BLOCKED**
- Scope: static research only; no service, database, credentials, or runtime isolation check used.

## Expected

An independently observed service process starts from a disposable deployment, has a disposable working directory, listens only on loopback, and opens only disposable database paths. Observe process cwd, every listener and actual file opens; configuration or source inspection alone is not sufficient.

## Actual and blocking reason

No service process was started: the requested runtime observations require a real service process, which this task prohibits starting. The reviewed entry point unconditionally starts `SEnvir`; the reviewed source does not establish a non-service mode that produces the required process, listeners and database opens. Thus neither startup nor runtime isolation was verified. This is not evidence that isolated startup is impossible, nor a failure of the service. No test database or credentials were used.

## Evidence summary (static inspection)

- `ServerCore/Program.cs` loads configuration then calls `SEnvir.StartServer()`; `SEnvir.EnvirLoop()` calls `StartEnvir`, `StartNetwork`, and `WebServer.StartWebServer`.
- `ServerLibrary/Envir/SEnvir.cs` binds both game and user-count TCP listeners using `Config.IPAddress`. `ServerLibrary/Envir/Config.cs` defaults that address to loopback, but runtime configuration and bound sockets must be checked.
- `ServerLibrary/Envir/WebServer.cs` can start three HTTP listeners when enabled; `Config.cs` contains wildcard HTTP prefix defaults. A safe run must disable them or explicitly configure and verify loopback for all listeners.
- `SEnvir.LoadDatabase` creates a default `Session(SessionMode.Users)`. `LibraryCore/MirDB/Session.cs` resolves its default database and backup roots against `AppDomain.CurrentDomain.BaseDirectory`, **not** the process cwd. A disposable cwd alone is therefore insufficient; deployment base, database, backup, and other relative paths all require isolation and observation.
- Smallest candidate for a separately authorized runtime check: build/publish into a disposable directory, provision exclusively synthetic disposable data and configuration, disable or loopback-bind every listener, launch with a disposable cwd, then inspect `/proc/<pid>/cwd`, process socket ownership and actual file opens (including transient opens). This is a proposed method, not a completed check; viability of synthetic initialization and complete tracing remains unverified.

## Commands used (no secrets)

All commands ran from `/workspace/zircon-qa-worktrees/issue247-pilot-20261221`, except the initial `cd` itself. Output was inspected only; no dynamic test was run.

```sh
cat AGENTS.md
git status --short --branch
git rev-parse HEAD
git remote -v
date -u +%FT%TZ
cat docs/SERVER_RUNTIME.md | head -100
rg -n 'TcpListener|IPAddress\.|Listen|System\.db|Users\.db|DatabasePath|Database/' ServerCore ServerLibrary/Envir LibraryCore/MirDB LibraryCore -g '*.cs' | head -100
rg -n 'Session|Database|CurrentDirectory|SetCurrentDirectory|StartServer|Config.Load|WebServer.Start|IPAddress|WebPrefix|BuyPrefix|IPNPrefix' ServerCore/Program.cs ServerLibrary/Envir/SEnvir.cs ServerLibrary/Envir/WebServer.cs ServerLibrary/Envir/Config.cs | head -100
rg -n 'class Config|class Session|System\.db|Users\.db|DatabasePath' ServerLibrary LibraryCore/MirDB ServerCore -g '*.cs' | head -70
git branch --list results/issue247/R10-service-isolation
cat ServerCore/Program.cs
sed -n '1,150p' LibraryCore/MirDB/Session.cs
sed -n '55,100p' ServerLibrary/Envir/WebServer.cs
sed -n '390,455p;1380,1405p' ServerLibrary/Envir/SEnvir.cs
rg -n 'IPAddress|WebPrefix|BuyPrefix|IPNPrefix|DatabaseKey|Encrypt|Path|Port' ServerLibrary/Envir/Config.cs | head -90
rg -n 'isolation|loopback|fixture|test.data|in.memory' ServerCore ServerLibrary.Tests tests -g '*.cs' -g '*.md' 2>/dev/null | head -50
```

No narrowly scoped dynamic check was run. To unblock, obtain explicit authorization for a disposable service process and confirm a safe synthetic database initialization and complete path/listener observation method.
