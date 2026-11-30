using Game.Battle.Ui;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.SettingsDialog.Views
{
	public class TouchSettingsOtherTabView : SettingsTabView
	{
		[field: Header("Controls")]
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
		public ToggleStateView UseAutoRepeatToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView VehicleAimPointToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView AimPointKickToggle { get; private set; }

		[field: SerializeField]
		public StepperView Helicopter { get; private set; }

		[field: Header("Other")]
		[field: SerializeField]
		public ToggleStateView InfoHintsToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView PresentationDialog { get; private set; }

		[field: SerializeField]
		public ToggleStateView KeyMarker3dInHud { get; private set; }

		[field: SerializeField]
		public StepperView Locale { get; private set; }

		[field: SerializeField]
		public StepperView SoundLocale { get; private set; }

		[field: SerializeField]
		public CompositeButtonView GameSupportButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView TermsButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView SuicideButton { get; private set; }

		[field: SerializeField]
		public StateGraphicColor SuicideState { get; private set; }

		[field: SerializeField]
		public MinSecTimerView SuicideTimer { get; private set; }

		[field: SerializeField]
		public CompositeButtonView SurrenderFederalButton { get; private set; }

		[field: SerializeField]
		public StateGraphicColor SurrenderFederalState { get; private set; }

		[field: SerializeField]
		public CompositeButtonView ChangeRegionButton { get; private set; }

		[field: SerializeField]
		public StateGraphicColor ChangeRegionState { get; private set; }

		[field: SerializeField]
		public SettingsElementView ChangeRegionSettingsElement { get; private set; }

		[field: SerializeField]
		public CompositeButtonView SkipTutorialButton { get; private set; }

		[field: SerializeField]
		public StateElementBase SkipTutorialState { get; private set; }

		[field: Header("Performance")]
		[field: SerializeField]
		public PerformanceInfoSettingsView PerformanceInfoSettingsView { get; private set; }

		[field: SerializeField]
		public ToggleStateView NetStatsToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView NetGraphToggle { get; private set; }
	}
}
