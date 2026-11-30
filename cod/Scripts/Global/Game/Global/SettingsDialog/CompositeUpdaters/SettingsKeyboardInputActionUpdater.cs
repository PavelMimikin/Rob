using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global.Localization;
using Game.Global.Settings;
using Game.Global.SettingsDialog.Views;
using Game.Shared;
using Game.Shared.Models.Screens;
using Inputs;
using Network.Config;
using UI;
using UnityEngine.Localization;

namespace Game.Global.SettingsDialog.CompositeUpdaters
{
	public class SettingsKeyboardInputActionUpdater : UpdaterPoolItem, IUpdater, IInputHandler
	{
		private readonly List<IUpdater> _updaters;

		private readonly List<IUpdater> _hotkeyUpdaters;

		private readonly Action _playSoundUITab;

		private readonly Action _onCopyRealmIdClicked;

		private readonly Action _confirm;

		private readonly string _battleRoom;

		private KeyboardMouseSettingsView _view;

		private IScreenModel _settingsModel;

		private GameSetting _gameSetting;

		private GlobalModel _globalModel;

		private SettingsTabsModel _tabsModel;

		private GlobalLocalizationKeys _localizationKeys;

		private Text<LocalizedString, string, int> _realmIdFormat;

		public ValueTuple<InputMask, IUpdater>[] Handlers { get; private set; }

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public SettingsKeyboardInputActionUpdater Init(GlobalModel globalModel, NetworkStatusModel networkStatusModel, KeyboardMouseSettingsView view, InputActions inputActions, GlobalLocalizationKeys localizationKeys, SettingsTabsModel tabsModel, ResolutionViewDescription resolutionViewDescription, GameConfig gameConfig, UpdaterPool updaterPool, IRegisterDisposable disposable, GlobalScreenContent globalScreenContent, SettingsPreset settingsPreset)
		{
			return null;
		}

		protected override void OnUpdate()
		{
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

		void IUpdater.Update()
		{
		}
	}
}
