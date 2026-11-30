using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.LootNode;

namespace Game.Battle.Entities.Building
{
	public class LootNodeTargetProvider : TargetProvider
	{
		private readonly TargetPriorityViewDescription _priority;

		private readonly LootNodesTargetActions _targetActions;

		private readonly HintTipKeys _hintTipKeys;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LootNodeModel _lootNode;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		public LootNodeTargetProvider(TargetPriorityViewDescription priority, LootNodesTargetActions targetActions, HintTipKeys hintTipKeys, IBattleEntitiesModel battleEntitiesModel, LootNodeModel lootNode, UnavailableTargetActionsKeys unavailableKeys)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
