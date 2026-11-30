using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Common;
using Game.Global.Settings;
using Game.Shared;
using Game.Shared.Models.Screens;
using Inputs;
using Network.Config;
using UI;
using UnityEngine.Localization;

namespace Game.Global.SettingsDialog.CompositeUpdaters
{
	public class SettingsTouchInputActionUpdater : UpdaterPoolItem, IInputHandler
	{
		private readonly List<IUpdater> _updaters;

		private readonly Action _playSoundUITab;

		private readonly Action _onCopyRealmIdClicked;

		private readonly Action _confirm;

		private GlobalModel _globalModel;

		private GlobalScreenContent _globalScreenContent;

		private IScreenModel _settingsModel;

		private GameSetting _gameSetting;

		private Text<LocalizedString, string, int> _realmIdFormat;

		public ValueTuple<InputMask, IUpdater>[] Handlers { get; private set; }

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public SettingsTouchInputActionUpdater Init(GlobalModel globalModel, NetworkStatusModel networkStatusModel, TouchSettingsDialogView view, InputActions inputActions, SettingsKeys settingsKeys, SettingsTabsModel tabsModel, GlobalScreenContent globalScreenContent, SettingsPreset settingsPreset, GameConfig gameConfig, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		private void PlaySoundUITab()
		{
		}

		private void OnCopyRealmIdClicked()
		{
		}

		private void Confirm()
		{
		}
	}
}
