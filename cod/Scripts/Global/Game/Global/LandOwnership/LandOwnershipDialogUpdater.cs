using Core;
using Core.Updater;
using Game.Common;
using Game.Realm.SettlementBuilding;
using Inputs;
using UnityEngine;

namespace Game.Global.LandOwnership
{
	public class LandOwnershipDialogUpdater : IUpdater
	{
		private readonly IUpdater[] _updaters;

		public LandOwnershipDialogUpdater(GlobalModel globalModel, InputActions inputActions, GlobalScreenContent globalScreenContent, SettlementBuildingViewDescriptions settlementBuildingViewDescriptions, Transform dialogContainer, InputHandlersManager inputHandlersManager, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
