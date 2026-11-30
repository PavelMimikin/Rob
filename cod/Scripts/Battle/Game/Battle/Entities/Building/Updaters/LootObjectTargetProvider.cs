using Framework.Core.Collections;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Battle.Use;
using Game.Global.Inventory;
using Game.Targets;
using Models.Models.AccessEntity;
using Models.Models.GatherSettlementCollections;
using Models.Models.LootObjectModel;
using Models.References.Location;
using Models.References.SecurityAlarm;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Building.Updaters
{
	public class LootObjectTargetProvider : TargetProvider
	{
		private readonly GatherSettlementCollectionsModel _gatherSettlementCollectionsModel;

		private readonly ILootObjectModel _lootObjectModel;

		private readonly LootObjectTargetActions _actions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly LocationSecurityAlarmDescription _securityAlarmDescription;

		private readonly UseHintViewDescription _useHintViewDescription;

		private readonly ITargetObject _targetObject;

		private readonly TargetItemWithRarity _nameWhenRequired;

		private readonly TargetItemWithRarity _nameWhenNotRequired;

		private readonly ComputedLocationDescription _location;

		private readonly ReadOnly.Dictionary<int, AccessEntityModel> _accessEntities;

		private readonly Text<LocalizedString> _requiredItem;

		public LootObjectTargetProvider(BattleModel battleModel, ILootObjectModel lootObjectModel, LootObjectTargetActions actions, UnavailableTargetActionsKeys unavailableKeys, InventoryItemViewDescriptions itemViewDescriptions, LocationSecurityAlarmDescription securityAlarmDescription, UseHintViewDescription useHintViewDescription, ITargetObject targetObject, TargetItemWithRarity nameWhenRequired, TargetItemWithRarity nameWhenNotRequired)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private AccessEntityModel GetLockingAccessEntity()
		{
			return null;
		}

		private void SetAlarmPictogram()
		{
		}
	}
}
