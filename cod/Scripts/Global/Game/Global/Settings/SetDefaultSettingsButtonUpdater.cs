using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using UI;

namespace Game.Global.Settings
{
	public class SetDefaultSettingsButtonUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private ModalDialogModel _modalDialogModel;

		private ClickButtonView _buttonView;

		private InputActions _inputActions;

		private GameSetting _gameSetting;

		private SettingsKeys _settingsKeys;

		private GlobalLocalizationKeys _globalLocalization;

		private ModalDialogData _openedDialogData;

		public SetDefaultSettingsButtonUpdater Init(ModalDialogModel modalDialogModel, ClickButtonView buttonView, InputActions inputActions, GameSetting gameSetting, SettingsKeys settingsKeys, GlobalLocalizationKeys globalLocalization)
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

		private static void Submit(ModalDialogModel modalDialogModel, GameSetting gameSetting)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
