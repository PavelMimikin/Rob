using Core.Updater;
using Game.Battle.Entities.Vehicles.Models;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Global.Character;
using Models.Models.InVehicle;
using Models.Models.WorldEntities;

namespace Game.Battle.Entities.BattleCharacter.InVehicle
{
	public class CharacterWarpInVehicleModelUpdater : IUpdater
	{
		private readonly InVehicleModel _inVehicleModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly VehiclesClientModel _vehiclesModel;

		private readonly SetMovementModel _setMovement;

		private readonly IRotationModel _setRotation;

		public CharacterWarpInVehicleModelUpdater(InVehicleModel inVehicleModel, WorldEntitiesModel worldEntitiesModel, VehiclesClientModel vehiclesModel, SetMovementModel setMovement, IRotationModel setRotation)
		{
		}

		public void Update()
		{
		}
	}
}
