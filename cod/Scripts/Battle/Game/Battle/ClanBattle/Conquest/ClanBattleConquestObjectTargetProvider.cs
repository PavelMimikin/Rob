using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;

namespace Game.Battle.ClanBattle.Conquest
{
	public class ClanBattleConquestObjectTargetProvider : TargetProvider
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ClanBattleConquestObjectTargetActions _targetActions;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		public ClanBattleConquestObjectTargetProvider(IBattleEntitiesModel battleEntitiesModel, ClanBattleConquestObjectTargetActions targetActions, UnavailableTargetActionsKeys unavailableKeys)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
