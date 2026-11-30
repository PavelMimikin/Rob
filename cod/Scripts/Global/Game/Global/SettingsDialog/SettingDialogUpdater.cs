using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global.Localization;
using Game.Global.Settings;
using Game.Global.Social;
using Game.Shared;
using Inputs;
using Network.Config;
using UnityEngine;

namespace Game.Global.SettingsDialog
{
	public class SettingDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private readonly SceneReloadRequiredModel _sceneReloadRequiredModel;

		private readonly SettingsTabsModel _tabsModel;

		private GlobalModel _globalModel;

		private GlobalLocalizationKeys _localizationKeys;

		private InputActions _inputActions;

		private InputHandlersManager _inputHandlersManager;

		private IInputHandler _inputActionUpdater;

		private IDisposable _viewDisposable;

		public SettingDialogUpdater Init(GlobalModel globalModel, NetworkStatusModel networkStatusModel, InputHandlersManager inputHandlersManager, InputActions inputActions, GlobalScreenContent globalScreenContent, BuiltInScreenContent builtInScreenContent, Transform parent, GameConfig gameConfig, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		private void TryOpenSceneReloadRequiredDialog()
		{
		}

		private void SetServerSettings(GameSetting gameSetting, SocialModel globalModelSocialModel)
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
