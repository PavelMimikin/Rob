using Core.Updater;
using Game.Battle.Entities.Vehicles.Models;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Global.Party;

namespace Game.Battle.Entities.Vehicles.Updaters
{
	public class VehicleMovementAndOrientationUpdater : IUpdater
	{
		private readonly VehiclePhysicsDataModel _physicsDataModel;

		private readonly SetMovementModel _movementModel;

		private readonly VehicleRotationModel _rotationModel;

		public VehicleMovementAndOrientationUpdater(VehiclePhysicsDataModel physicsDataModel, SetMovementModel movementModel, VehicleRotationModel rotationModel)
		{
		}

		public void Update()
		{
		}
	}
}
