using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarControlOwner;
using Models.Models.CarDriveInput;
using Models.Models.CarSteering;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.TickDataModels.Vehicle;
using Models.Physics.PhysicsBodies;
using Models.References.Car;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "driveInput", "carMoveInput", "controlOwner", "handBrake", "steering", "horn", "transformTickData", null })]
	public class CarControllerApplyCarInputByParkingSystem : System<ValueTuple<PhysicsBodyId, CarDriveInputModel, IPrimitiveModel<CarMoveInputDescription>, CarControlOwnerModel, IPrimitiveModel<bool>, CarSteeringModel, IPrimitiveModel<bool>, ValueTuple<VehicleTransformTickDataModel>>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public CarControllerApplyCarInputByParkingSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
