using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Shared;
using Inputs;
using Network.Config;
using UnityEngine;

namespace Game.Battle.Settings
{
	public class BattleSettingsDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private IUpdater _updater;

		private IUpdater _buttonsInteractableModelUpdater;

		public BattleSettingsDialogUpdater Init(BattleModel battleModel, GlobalModel globalModel, IRegisterDisposable disposable, InputHandlersManager inputHandlersManager, InputActions inputActions, GlobalScreenContent globalScreenContent, BuiltInScreenContent builtInScreenContent, Transform parent, GameConfig gameConfig, UpdaterPool updaterPool, NetworkStatusModel networkStatusModel)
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
