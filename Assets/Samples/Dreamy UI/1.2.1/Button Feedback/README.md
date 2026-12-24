# Button Feedback

Each feedback is a separate editable UIButtonFeedbackPreset asset: None, SoftPress, SquashStretch, Pop, Jelly, DepthPress. Import this sample through Package Manager, or create your own assets with Assets > Create > Dreamy > UI > Button Feedback Preset.

- Add UIButtonFeedback to a Unity Button, with its visible content under a Visual child. The root keeps layout and raycast geometry.
- Select a Preset asset. Customize copies its values into local settings for a one-button override.
- Open Preset library to edit Assets/Resources/Dreamy/UI/ButtonFeedbackDefaults.asset. The library contains a list of preset assets and a Default preset selected from that list. New components receive this default directly; existing components keep their assigned assets.
- Reset/Load Default References fills missing Visual and Preset references. Runtime ResetFeedback stops owned motion and restores the captured transform.

The component handles visual pointer feedback only. There are no events/callbacks, click subscriptions, transactions, audio or haptic hooks. Exit/cancel returns gently, while release inside plays the rebound. Disable/destroy restores the visual.

Default timing: press 0.075 s, release 0.2 s, unscaled time. SquashStretch presses to X 1.08/Y 0.88, Pop releases to XY 1.10, Jelly alternates squash/stretch with decreasing amplitude, DepthPress moves local Y down 4 units. Values are relative to authored visual scale. Use separate transforms for panel animation and button feedback.
