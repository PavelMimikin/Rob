using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Entities.Building.Updaters;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.CrouchStandUp;

namespace Game.Battle.Entities.Cargo
{
	public class CargoTargetProvider : TargetProvider
	{
		private readonly CargoTargetActions _targetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		public CargoTargetProvider(CargoTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, CrouchStandUpModel crouchStandUpModel, UnavailableTargetActionsKeys unavailableKeys)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
