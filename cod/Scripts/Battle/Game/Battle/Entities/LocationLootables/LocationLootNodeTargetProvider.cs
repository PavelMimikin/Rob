using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.LootNode;
using UnityEngine.Localization;

namespace Game.Battle.Entities.LocationLootables
{
	public class LocationLootNodeTargetProvider : TargetActionsProvider
	{
		private readonly LocationLootNodeTargetActions _targetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LootNodeModel _lootNode;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly LocalizedString _unavailableRoleNotification;

		private readonly LocalizedString _unavailableRoleDescription;

		public LocationLootNodeTargetProvider(LocationLootNodeTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, LootNodeModel lootNode, UnavailableTargetActionsKeys unavailableKeys)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}
