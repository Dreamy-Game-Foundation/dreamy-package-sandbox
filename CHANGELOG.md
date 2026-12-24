# Changelog

## [Unreleased]

### 2026-12-24 — Stable source versions and remote synchronization

- Promote Dreamy Debugger to 0.3.0 without a prerelease suffix at the user's request; synchronize package/runtime/User-Agent labels and release documentation.
- Merge remote handoff/design work and MCP extensions; preserve current MCP 2.2.0 binaries/generated skills and verified UI/font snapshot. Advance ThunderPunch to the remote-published revision.
- Prepare source tags UI v1.3.0 and Debugger v0.3.0 and push package branches before the parent project. Preserve the recorded device/performance and UI PlayMode verification gaps.

### 2026-12-24 — UI feedback, package versions and sandbox snapshot

- Prepare Dreamy UI 1.3.0 with nine visual-only feedback presets, default library/customization/reset, unscaled lifecycle handling, ScrollRect drag cancellation and global Reduce Motion. Use SoftPress for new assignments in the sandbox; preserve existing presets and Button callbacks.
- Advance Dreamy Debugger to 0.3.0-preview.7 for the existing Scene inspection, screenshot/reporting and relay setup candidate. Synchronize runtime and diagnostic version labels; keep device/performance/distribution gates open.
- Record the already versioned Audio 1.1.1 revision and its published playback-control and button-trigger changes without another version bump.
- Fix the Rate Us Addressables entry and Foundation feedback definition binding; retain repair command and regression fixtures. Include panel visuals, imported presets/samples and verification evidence.
- Snapshot existing MCP 2.2.0/NuGet updates, Coplay dependency, generated agent skills, Sirenix removal, font/prefab changes and Unity project settings as requested. Preserve imported sample version folders.
- Latest UI evidence: 30/30 focused EditMode checks passed; Enter/Exit PlayMode reports uncleaned _ServiceManager even after empty-scene isolation. No physical Android/iOS or performance certification. Commit preparation does not create tags or push.

### 2026-12-01 — Dreamy UI 1.2.0 và IvanMurzak MCP

- Upgrade Dreamy UI to 1.2.0: opt-in unscaled tween playback for pause UI with Auto/Manual overrides, show/hide delays, stagger and combined effects. Preserve existing scaled defaults.
- Replace Coplay MCP with IvanMurzak Unity MCP 1.17.0 through OpenUPM; synchronize lockfile/registry settings and include restored NuGet dependencies.
- Document sandbox-local connection settings and retain fresh MCP receipts: 44/44 tween EditMode tests passed on Unity 6000.4.12f1. No visual PlayMode/device claim.


### 2026-11-06 — Debugger landscape layout 0.1.2

- Use compact full-screen-anchored HUD without safe-area insets or DPI boosting, retaining a separate minimum-48px transparent grip target.
- Fit and center PIN/passphrase in landscape/portrait, hide HUD during access entry and keep the tap trigger visually invisible. Keep navigation visible on short screens and update safe-area sizers in Simulator/players.
- Fresh final Git package parity and 92 EditMode/69 rendered PlayMode tests passed; screenshots/limits are recorded in docs/evidence/debugger/landscape-layout.

### 2026-11-06 — Debugger Git import hotfix 0.1.1

- Reproduce and fix CS0234/CS0246 in fresh UPM Git consumers: narrow the package data ignore rule so eight option-control scripts and eight metas are shipped. Preserve asmdefs and GUIDs.
- Add exact installed Git/source parity acceptance alongside archive checks; fresh Git import with sample passes 92 EditMode and 64 PlayMode tests. Package fix is available on origin/main at d793eb1.

### 2026-11-06 — Commit pending package and project changes

- Prepare Editor Tools 1.1.0 with Game View Screenshot/clipboard/countdown tools and the configurable Clear Save Data shortcut; align minimum Unity to its existing 6000.4 toolbar requirement.
- Version pending package-content changes as Economy 0.8.1, Missions 0.3.1, Tutorial 0.1.1 and Feedback 0.4.1, with matching README/changelog entries. Keep already-versioned Audio 1.0.5 and Debugger 0.1.0.
- Commit the existing debugger project configuration/startup settings, sample import relocation, BootstrapScene cleanup, generated localization font changes, screenshot and Audio/Editor capture evidence. Preserve imported sample snapshots rather than overwriting custom code.
- Pin committed submodule revisions; record fresh checks separately from historical GUI/device receipts. No tag/publication is part of this checkpoint.

- Correct package release ordering above historical v1.x tags: Assets 1.0.1, Audio 1.0.3, DataConfig 1.0.1, Datasave 1.0.1, Editor Tools 1.0.1, and UI 1.0.5.
- Synchronize package metadata, release notes, Audio sample import documentation, and the UI Assets dependency/lock entry.
- Preserve existing tags, unchanged package versions/minimum dependencies, and imported sample snapshots.

## [0.2.1] - 2026-10-16

- Integrate Economy 0.6.0: load Coin/Gem suggestion panels through PanelManager addresses and register presenters through the shared factory.
- Remove suggestion prefab fields and the NotEnoughResourcesPanel fallback from GameInstaller and Bootstrap; unmapped shortages return PresentationUnavailable.
- Migrate prefab components and Addressables entries through Unity MCP while preserving authored layout and bindings; replace the setup generator with a read-only validator.
- Validate 90 managed tests, 17 recovery EditMode tests and 5 popup PlayMode tests; Unity Console has no errors.

## [0.1.1] - 2026-10-12

- Synchronize portable Economy resource-holder and Shop feedback prefabs with sandbox authoring.
- Release Core 1.2.0 pooling contracts and an importable Core Demo with injected pooling usage.
- Release Economy 0.2.1, Shop 0.1.2 and Feedback 0.4.0; pin their committed submodule revisions.
- Integrate owned LeanPool lifecycle, save initialization, confirmed purchase presentation, Canvas UI bursts and camera rebinding in the sandbox.
- Preserve imported sample version folders as existing Unity import snapshots; fresh imports use the updated package versions. Basic Feedback remains independent of optional DOTween/URP attachments present in the sandbox.

Validation results are recorded in `docs/evidence/samples-release/summary.json`.
