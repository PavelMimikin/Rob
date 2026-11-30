using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Shared;
using Inputs;
using Network.Connections;
using UI;
using UnityEngine;

namespace Game.Global
{
	public class SwitchRealmDialogUpdater : IUpdater
	{
		private const int _realmIdMaxLength = 10;

		private readonly IUpdater _updater;

		private readonly RegionsInfoModel _regionsInfo;

		private readonly SwitchRealmLocalization _switchRealmLocalization;

		public SwitchRealmDialogUpdater(SwitchRealmDialogModel switchRealmDialogModel, GlobalModel globalModel, GlobalScreenContent globalScreenContent, Transform uiParent, InputActions inputActions, InputHandlersManager inputHandlersManager, IRoomConnections roomConnections, NetworkStatusModel networkStatusModel, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
		}

		private bool ValidateLength(string text, out IText error)
		{
			error = null;
			return false;
		}

		public void Update()
		{
		}
	}
}
