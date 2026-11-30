using UI;
using UnityEngine;

namespace Game.Global.SettingsDialog.Views
{
	public class KeyboardMouseSettingsControlsTabView : SettingsTabView
	{
		[field: SerializeField]
		public ToggleStateView AimAssistStateToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView AimAssistLawlessStateToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView AutoFireStateToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView AutoAimStateToggle { get; private set; }

		[field: SerializeField]
		public SliderView SensitivitySlider { get; private set; }

		[field: SerializeField]
		public SliderView SensitivityAimSlider { get; private set; }

		[field: SerializeField]
		public ToggleStateView InvertMouseYToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView UseAutoRepeatToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView VehicleAimPointToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView AimPointKickToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView HoldSprintToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView HoldAimToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView HoldCrouchToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView CloseInfoDialogOnCameraMoveToggle { get; private set; }

		[field: SerializeField]
		public StepperView Helicopter { get; private set; }

		[field: SerializeField]
		public SettingsElementView HelicopterSettingsElement { get; private set; }

		[field: SerializeField]
		public ControlBinderPanelView ControlBinderPanelView { get; private set; }
	}
}
