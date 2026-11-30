using System;
using System.Collections.Generic;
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
	public class TouchSettingsTabsUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private readonly List<IDisposable> _tabsContents;

		private readonly List<ILoadedContent> _loadedTabs;

		private readonly Action _openBlackList;

		private readonly Action _changeRegion;

		private GlobalModel _globalModel;

		private NetworkStatusModel _networkStatusModel;

		private TouchSettingsDialogView _view;

		private InputActions _inputActions;

		private GlobalLocalizationKeys _localizationKeys;

		private SettingsTabsModel _tabsModel;

		private TouchSettingsElementsTooltipUpdater _tooltipUpdater;

		private GameConfig _gameConfig;

		private UpdaterPool _updaterPool;

		private IRegisterDisposable _disposable;

		private GlobalScreenContent _globalScreenContent;

		private SettingsPreset _settingsPreset;

		private GameSetting _gameSetting;

		private TouchSettingsSoundTabView _soundTab;

		private TouchSettingsSocialTabView _socialTab;

		private TouchSettingsOtherTabView _otherTab;

		private SettingsTabView _shownTab;

		private SettingsTabsModel.Tab _shownTabId;

		public TouchSettingsTabsUpdater Init(GlobalModel globalModel, NetworkStatusModel networkStatusModel, TouchSettingsDialogView view, InputActions inputActions, GlobalLocalizationKeys localizationKeys, SettingsTabsModel tabsModel, TouchSettingsElementsTooltipUpdater tooltipUpdater, GameConfig gameConfig, UpdaterPool updaterPool, IRegisterDisposable disposable, GlobalScreenContent globalScreenContent, SettingsPreset settingsPreset)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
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

		private void InitGraphicsTab(TouchSettingsGraphicsTabView view)
		{
		}

		private TouchSettingsSoundTabView CreateSoundTab()
		{
			return null;
		}

		private TouchSettingsSocialTabView CreateSocialTab()
		{
			return null;
		}

		private TouchSettingsOtherTabView CreateOtherTab()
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

		void IUpdater.Update()
		{
		}
	}
}
