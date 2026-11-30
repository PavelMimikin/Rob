using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;

namespace Game.Battle.CustomizationInteraction
{
	public class CustomizationInteractionTargetProvider : TargetActionsProvider
	{
		private readonly CustomizationInteractionTargetActions _targetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		public CustomizationInteractionTargetProvider(CustomizationInteractionTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}
