using Core.Pool;
using Core.Updater;
using Game.Battle.Ui;
using Game.Common;
using Game.Global.SettingsDialog.Views;
using Game.Global.Tutorial;
using Game.Shared;
using Models.Models.UserRegion;
using UI;
using UnityEngine.Localization;
using Utils.UiState;

namespace Game.Global.SettingsDialog.Updaters
{
	public class SettingsDialogViewUpdater : UpdaterPoolItem, IUpdater
	{
		private enum ButtonColorState
		{
			Active = 0,
			InActive = 1
		}

		private SettingsDialogModel _dialogModel;

		private CompositeButtonView _suicideButton;

		private StateGraphicColor _suicideState;

		private MinSecTimerView _suicideTimer;

		private CompositeButtonView _surrenderFederalButton;

		private StateGraphicColor _surrenderFederalState;

		private CompositeButtonView _skipTutorialButton;

		private StateElementBase _skipTutorialStateElement;

		private CompositeButtonView _changeRegionButton;

		private StateGraphicColor _changeRegionState;

		private SettingsElementView _changeRegionSettingsElement;

		private SwitchRealmViewDescription _switchRealmViewDescription;

		private TutorialModel _tutorialModel;

		private bool? _cooldownActive;

		private string _lastRegion;

		private UserRegionModel _userRegionModel;

		private NetworkStatusModel _networkStatusModel;

		private bool? _changeRegionIsInteractive;

		private Locale _lastLocale;

		public SettingsDialogViewUpdater Init(GlobalModel globalModel, NetworkStatusModel networkStatusModel, CompositeButtonView suicideButton, StateGraphicColor suicideState, MinSecTimerView suicideTimer, CompositeButtonView surrenderFederalButton, StateGraphicColor surrenderFederalState, CompositeButtonView skipTutorialButtonView, StateElementBase skipTutorialStateElement, CompositeButtonView changeRegionButton, StateGraphicColor changeRegionState, SettingsElementView changeRegionSettingsElement, GlobalScreenContent globalScreenContent)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
