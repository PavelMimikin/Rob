using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.CrouchStandUp;

namespace Game.Battle.LocationEvents
{
	public class LocationEventCargoTargetProvider : TargetProvider
	{
		private readonly LocationEventCargoTargetActions _targetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		public LocationEventCargoTargetProvider(LocationEventCargoTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, CrouchStandUpModel crouchStandUpModel, UnavailableTargetActionsKeys unavailableKeys)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
