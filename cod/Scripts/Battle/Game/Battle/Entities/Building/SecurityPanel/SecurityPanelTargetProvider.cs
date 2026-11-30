using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.SecurityAlarm;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.SecurityPanel;

namespace Game.Battle.Entities.Building.SecurityPanel
{
	public class SecurityPanelTargetProvider : TargetProvider
	{
		private readonly SecurityPanelModel _panelModel;

		private readonly SecurityPanelTargetActions _actions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly UnityRaycastTargetOptions _targetOptions;

		public SecurityPanelTargetProvider(SecurityPanelModel panelModel, SecurityPanelTargetActions actions, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
