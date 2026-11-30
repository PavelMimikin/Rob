using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Global.Inventory;
using Game.Targets;
using Models.Models.GatherSettlementCollections;
using Models.Models.LootObjectModel;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.Entities.LocationLootables
{
	public class LocationLootObjectTargetProvider : TargetActionsProvider
	{
		private readonly GatherSettlementCollectionsModel _gatherSettlementCollectionsModel;

		private readonly ILootObjectModel _lootObjectModel;

		private readonly LocationLootObjectTargetActions _actions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly ITargetObject _targetObject;

		private readonly TargetItemWithRarity _nameWhenRequired;

		private readonly TargetItemWithRarity _nameWhenNotRequired;

		private readonly Text<LocalizedString> _requiredItem;

		private readonly LocalizedString _unavailableRoleNotification;

		private readonly LocalizedString _unavailableRoleDescription;

		public LocationLootObjectTargetProvider(BattleModel battleModel, ILootObjectModel lootObjectModel, LocationLootObjectTargetActions actions, UnavailableTargetActionsKeys unavailableKeys, InventoryItemViewDescriptions itemViewDescriptions, ITargetObject targetObject, TargetItemWithRarity nameWhenRequired, TargetItemWithRarity nameWhenNotRequired)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}
