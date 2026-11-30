using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.UiUpdater
{
	public class RequirementItemsMarkersUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public RequirementItemsMarkersUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		private void AddRequirementMarker(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, Vector3 position, List<IUpdater> updaterList, InventoryItemDescription requirementItem, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
