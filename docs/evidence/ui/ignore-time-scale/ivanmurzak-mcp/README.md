# IvanMurzak MCP migration and UI recheck

Replaced `com.coplaydev.unity-mcp` with `com.ivanmurzak.unity.mcp` 1.14.3 through OpenUPM. Version matches installed unity-mcp-cli 1.14.3; server 9.6.4. Unity resolved packages-lock and restored plugin dependencies under Assets/Plugins/NuGet.

Project local configuration: UserSettings/AI-Game-Developer-Config.json (Custom mode, localhost port 29032, keepConnected/keepServerRunning enabled). Codex global and active Orca account MCP endpoints updated to http://127.0.0.1:29032/mcp; old unityMCP entry remains disabled. Existing chat tool bindings may require a new session to reload config; verification used the project-bound CLI HTTP transport directly.

`editor.json` confirms dreamy-package-sandbox, Unity 6000.4.12f1, and test result counts. `tests.json` is the fresh tests-run receipt: 44 passed, zero failures. No UI source changes were required during this recheck. This is EditMode behavior verification, not a visual PlayMode/device review.

Recheck while Editor is open:

```sh
unity-mcp-cli rql 'editor | select projectPath isCompiling' --no-start
unity-mcp-cli run-tool tests-run --no-start --input '{"testMode":"EditMode","testClass":"Dreamy.UI.Tests.Editor.UITweenPlayerTests"}'
```

The plugin reports a project-path-with-spaces advisory in Console; it did not prevent connection or these tests. Initial CLI attempts to auto-start a headless editor did not recognize the Hub-renamed running Editor and failed; no Editor was terminated. The existing Coplay bridge was used only to request package resolution in the confirmed sandbox before switching to IvanMurzak.

## Release recheck — 2026-12-01

The installed plugin was subsequently updated to 1.17.0 (server 9.6.5). The sandbox manifest and lockfile retain this installed version. `release-tests.json` records the final UI 1.2.0 test run using CLI 1.14.3 over the same local HTTP endpoint. Earlier receipts above remain historical 1.14.3 migration evidence.
