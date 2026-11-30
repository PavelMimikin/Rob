using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Shared.Models.Screens;
using UI;

namespace Game.Global.Settings
{
	public class CloseSettingsButtonUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private ModalDialogModel _modalDialogModel;

		private CompositeButtonView _buttonView;

		private GameSetting _gameSetting;

		private ScreenModel _settingsDialog;

		private SettingsKeys _settingsKeys;

		private GlobalLocalizationKeys _globalLocalization;

		private InputActions _inputActions;

		private ModalDialogData _openedDialogData;

		public CloseSettingsButtonUpdater Init(ModalDialogModel modalDialogModel, CompositeButtonView buttonView, GameSetting gameSetting, ScreenModel settingsDialog, SettingsKeys settingsKeys, GlobalLocalizationKeys globalLocalization, InputActions inputActions)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void OpenConfirmCancelDialog()
		{
		}

		private static void Submit(GameSetting gameSetting, ModalDialogModel modalDialogModel, ScreenModel settingsDialog)
		{
		}

		private static void Cancel(GameSetting gameSetting, ModalDialogModel modalDialogModel, ScreenModel settingsDialog)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
