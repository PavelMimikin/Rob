using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;

namespace Game.Battle.Interaction.Custom
{
	public class CustomInteractionTargetProvider : TargetProvider
	{
		private readonly CustomInteractionTargetActions _actions;

		private readonly CustomInteractionView _view;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		public CustomInteractionTargetProvider(CustomInteractionTargetActions actions, CustomInteractionView view, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
