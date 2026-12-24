# Foundation button feedback styles

Added Punch, Tilt and Lift as editable assets, with independently tuned intensity/duration/angle/distance. Library now has nine presets including None; Foundation uses eight active motion types across 19 buttons.

| Button | Preset |
| --- | --- |
| AddScoreButton | Pop |
| DamageButton | Punch |
| HealButton | Jelly |
| SaveButton | DepthPress |
| LoadButton | SquashStretch |
| ShopButton | Lift |
| DailyRewardButton | Pop |
| SoundButton | Punch |
| SettingsButton | SoftPress |
| RateUsButton | Tilt |
| MissionsButton | Lift |
| ProgressionButton | SquashStretch |
| LuckyWheelButton | Jelly |
| TutorialButton | SoftPress |
| EconomyButton | DepthPress |
| FeedbackButton | Tilt |
| OnlineRewardButton | Pop |
| ToggleButton | SoftPress |
| CloseButton | SoftPress |

70/70 relevant tests passed in Unity 6000.4.12f1. See `verification.json`, `tests.json`, `prefab-reload.json` and `render-geometry.json` for precise methods and limits. Button bindings and hit areas stay on the original roots; each feedback uses a dedicated child visual. The inherited panel tween settings remain on their parents.
