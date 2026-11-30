using System;
using System.Collections.Generic;
using Analytics.ClientEvents;
using Content.ContentWrappers;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global.Localization;
using Game.Global.Settings;
using Game.Global.SettingsDialog.Views;
using Game.Shared;
using Network.Config;
using UI;

namespace Game.Global.SettingsDialog.CompositeUpdaters
{
	public class KeyboardMouseSettingsTabsUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private readonly List<IDisposable> _tabsContents;

		private readonly List<ILoadedContent> _loadedTabs;

		private readonly Action _openBlackList;

		private readonly Action _changeRegion;

		private GlobalModel _globalModel;

		private NetworkStatusModel _networkStatusModel;

		private KeyboardMouseSettingsView _view;

		private InputActions _inputActions;

		private GlobalLocalizationKeys _localizationKeys;

		private SettingsTabsModel _tabsModel;

		private KeyboardSettingsElementsTooltipUpdater _tooltipUpdater;

		private ResolutionViewDescription _resolutionViewDescription;

		private GameConfig _gameConfig;

		private UpdaterPool _updaterPool;

		private IRegisterDisposable _disposable;

		private GlobalScreenContent _globalScreenContent;

		private SettingsPreset _settingsPreset;

		private GameSetting _gameSetting;

		private KeyboardMouseSettingsSoundTabView _soundTab;

		private KeyboardMouseSettingsControlsTabView _controlsTab;

		private KeyboardMouseSettingsSocialTabView _socialTab;

		private KeyboardMouseSettingsOtherTabView _otherTab;

		private KeyboardInputControlBinderUpdater _controlBinderUpdater;

		private SettingsTabView _shownTab;

		private SettingsTabsModel.Tab _shownTabId;

		public KeyboardMouseSettingsTabsUpdater Init(GlobalModel globalModel, NetworkStatusModel networkStatusModel, KeyboardMouseSettingsView view, InputActions inputActions, GlobalLocalizationKeys localizationKeys, SettingsTabsModel tabsModel, KeyboardSettingsElementsTooltipUpdater tooltipUpdater, ResolutionViewDescription resolutionViewDescription, GameConfig gameConfig, UpdaterPool updaterPool, IRegisterDisposable disposable, GlobalScreenContent globalScreenContent, SettingsPreset settingsPreset)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private ClientEventLabel MapTabToTag(SettingsTabsModel.Tab tab)
		{
			return ClientEventLabel.None;
		}

		private void ShowTab(SettingsTabsModel.Tab tab)
		{
		}

		private SettingsTabView GetTab(SettingsTabsModel.Tab tab)
		{
			return null;
		}

		private TTabView LoadTab<TTabView>(LoadedComponentContent<TTabView> content) where TTabView : SettingsTabView
		{
			return null;
		}

		private void InitGraphicsTab(KeyboardMouseSettingsGraphicsTabView view)
		{
		}

		private KeyboardMouseSettingsSoundTabView CreateSoundTab()
		{
			return null;
		}

		private KeyboardMouseSettingsControlsTabView CreateControlsTab()
		{
			return null;
		}

		private KeyboardMouseSettingsSocialTabView CreateSocialTab()
		{
			return null;
		}

		private KeyboardMouseSettingsOtherTabView CreateOtherTab()
		{
			return null;
		}

		private void SkipTutorial()
		{
		}

		private void CreateSoundStepperUpdaters(params StepperView[] stepperViewList)
		{
		}

		private void OnChangeRegionClicked()
		{
		}

		private void OpenBlackList()
		{
		}

		private bool HasFocusedInputField()
		{
			return false;
		}

		void IUpdater.Update()
		{
		}
	}
}
