using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Entities.Car.Models;
using Game.Battle.Target;
using Game.Common;
using Game.Global;
using Game.Global.Clan.Model;
using Game.Targets;
using Models.Models.BreachStateEntity;
using Models.Models.Car;
using Models.Models.WorldEntities;
using Models.References;
using Models.References.Inventory;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Car
{
	public class CarTrunkTargetProvider : TargetProvider
	{
		private readonly BattleModel _battleModel;

		private readonly CarTrunkTargetActions _targetActions;

		private readonly BreachStateEntityModel _breachStateEntityModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CarInventoryModel _carInventoryModel;

		private readonly CarModel _carServerModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly IEnumerable<InventoryItemDescription> _vehicleTrunkBreachItems;

		private readonly LocalizedString _breachUnavailableByItem;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly BattleModeDescription _battleMode;

		private readonly ClanModel _clanModel;

		public CarTrunkTargetProvider(GlobalModel globalModel, BattleModel battleModel, CarTrunkTargetActions targetActions, BreachStateEntityModel breachStateEntityModel, IBattleEntitiesModel battleEntitiesModel, CarInventoryModel carInventoryModel, CarModel carServerModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private void UpdateBreachTrunk(bool isKnocked)
		{
		}
	}
}
