using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Player;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.BreachEntity;
using Models.References.Inventory;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Door
{
	public class LocationDoorTargetProvider : TargetProvider
	{
		private readonly HintTipKeys _hintTipKeys;

		private readonly LocationDoorEntityModel _entityModel;

		private readonly UnityRaycastTargetOptions _raycastTargetOptions;

		private readonly INow _now;

		private readonly LocationDoorTargetActions _actions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly LocalizedString _breachUnavailableByItem;

		private readonly BreachEntityModel _breachEntity;

		public LocationDoorTargetProvider(BattleModel battleModel, HintTipKeys hintTipKeys, BattleScreenContent screenContent, LocationDoorEntityModel entityModel, LocationDoorTargetActions actions)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private ITargetAction GetUnlockStateTargetAction()
		{
			return null;
		}

		private ITargetAction GetUnlockAction(bool hasCargoInHands, bool inKnockout)
		{
			return null;
		}

		private ITargetAction GetMultiUnlockAction(bool hasCargoInHands, bool inKnockout)
		{
			return null;
		}

		private ITargetAction GetUnlockWithKeyAction(InventoryItemDescription requirementItem, bool hasCargoInHands, bool isKnockout, PlayerClientModel player)
		{
			return null;
		}
	}
}
