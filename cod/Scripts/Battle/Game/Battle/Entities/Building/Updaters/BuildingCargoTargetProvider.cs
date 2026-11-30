using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.BuildingCargoModel;
using Models.Models.CrouchStandUp;
using UnityEngine;

namespace Game.Battle.Entities.Building.Updaters
{
	public class BuildingCargoTargetProvider : TargetProvider
	{
		private readonly Collider _collider;

		private readonly UnityRaycastTargetOptions _targetOptions;

		private readonly CargoTargetActions _targetActions;

		private readonly IBuildingCargoModel _cargoModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private ITargetAction _wasTargetAction;

		public BuildingCargoTargetProvider(CargoTargetActions targetActions, IBuildingCargoModel cargoModel, IBattleEntitiesModel battleEntitiesModel, CrouchStandUpModel crouchStandUpModel, UnavailableTargetActionsKeys unavailableKeys)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
