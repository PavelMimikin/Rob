using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;

namespace Game.Battle.EntityModel.Roulette
{
	public class RouletteTargetProvider : TargetActionsProvider
	{
		private readonly RouletteTargetActions _actions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		public RouletteTargetProvider(RouletteTargetActions actions, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}
