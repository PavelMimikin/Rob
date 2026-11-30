using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarBurnoutInput;
using Models.Models.CarDriveInput;
using Models.Models.CarHandBrakeInput;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.TickDataModels.Car;
using Models.Models.TickDataModels.Vehicle;
using Models.Physics.PhysicsBodies;
using Models.References.Car;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"bodyId", "driveInput", "carMoveInput", "carDescription", "transformTickData", "handBrake", "handBrakeInput", "stateTickData", "burnoutInput", null,
		null
	})]
	public class CarControllerApplyCarInputByPartialPredictionSystem : System<ValueTuple<PhysicsBodyId, CarDriveInputModel, IPrimitiveModel<CarMoveInputDescription>, CarDescription, VehicleTransformTickDataModel, IPrimitiveModel<bool>, CarHandBrakeInputModel, ValueTuple<CarStateTickDataModel, CarBurnoutInputModel>>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public CarControllerApplyCarInputByPartialPredictionSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private void ApplyParkingInput(CarDriveInputModel driveInput, float linearVelocityAlongZ)
		{
		}

		private void ApplyDriverLastInput(CarDescription carDescription, CarDriveInputModel driveInput, IPrimitiveModel<CarMoveInputDescription> carMoveInput, CarHandBrakeInputModel handBrakeInput, IPrimitiveModel<bool> handBrake, CarBurnoutInputModel burnoutInput, float linearVelocityAlongZ)
		{
		}
	}
}
