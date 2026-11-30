using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Helicopter;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.Helicopter;

namespace Game.Battle.Entities.Helicopter.Updaters
{
	public class HelicopterTrunkTargetProvider : TargetProvider
	{
		private readonly HelicopterTrunkTargetActions _targetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly HelicopterModel _helicopterModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		public HelicopterTrunkTargetProvider(HelicopterTrunkTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, HelicopterModel helicopterModel, UnavailableTargetActionsKeys unavailableKeys)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
