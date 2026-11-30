using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;

namespace Game.Battle.DialogInteraction
{
	public class DialogInteractionTargetProvider : TargetActionsProvider
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly DialogInteractionTargetActions _targetAction;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		public DialogInteractionTargetProvider(IBattleEntitiesModel battleEntitiesModel, DialogInteractionTargetActions targetAction, UnavailableTargetActionsKeys unavailableKeys)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}
