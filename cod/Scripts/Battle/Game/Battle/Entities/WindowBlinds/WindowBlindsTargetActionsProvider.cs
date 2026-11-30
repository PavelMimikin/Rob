using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;

namespace Game.Battle.Entities.WindowBlinds
{
	public class WindowBlindsTargetActionsProvider : TargetProvider
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly WindowBlindsEntityModel _entityModel;

		private readonly WindowBlindsTargetActions _targetActions;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		public WindowBlindsTargetActionsProvider(IBattleEntitiesModel battleEntitiesModel, WindowBlindsEntityModel entityModel, WindowBlindsTargetActions targetActions, UnavailableTargetActionsKeys unavailableKeys)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
