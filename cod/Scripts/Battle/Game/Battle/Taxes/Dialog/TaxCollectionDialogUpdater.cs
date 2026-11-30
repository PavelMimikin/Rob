using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Inputs;
using Models.Models.InteractRaycast;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.Taxes.Dialog
{
	public class TaxCollectionDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly TaxCollectionDialogModel _dialogModel;

		private readonly TaxCollectionDialogView _dialogView;

		private IUpdater _activeTabUpdater;

		public TaxCollectionDialogUpdater(GlobalModel globalModel, BattleModel battleModel, Transform dialogContainer, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IRoomConnections roomConnections, InteractRaycastModel interactRaycastModel, InputActions inputActions, InputHandlersManager inputHandlersManager, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
