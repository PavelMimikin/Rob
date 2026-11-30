using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.TickDataModels.Car;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;
using Models.Physics.RigidBodies.Data;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "carStateTickData", "isStuckInSurfaceModel", "sleepTickData", "wheels", "isPartialPrediction" })]
	public class CarControllerStuckSurfaceSystem : System<ValueTuple<PhysicsBodyId, CarStateTickDataModel, IPrimitiveModel<bool>, VehicleSleepTickDataModel, VehicleWheelGroundTickDataModel[], bool>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public CarControllerStuckSurfaceSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private void StuckInSurfaceStateHandle(ref RigidBodyData body, IPrimitiveModel<bool> isStuckInSurfaceModel, CarStateTickDataModel carStateTickData, VehicleWheelGroundTickDataModel[] wheels, bool isPartialPrediction)
		{
		}

		private void NotStuckInSurfaceStateHandle(ref RigidBodyData body, IPrimitiveModel<bool> isStuckInSurfaceModel, CarStateTickDataModel carStateTickData, VehicleWheelGroundTickDataModel[] wheels, bool isPartialPrediction)
		{
		}

		private bool IsAtLeastOneWheelTouchGroundWithStuckSurfaceType(VehicleWheelGroundTickDataModel[] wheels)
		{
			return false;
		}

		private void SlowDownByStuckSurface(ref RigidBodyData body)
		{
		}

		private void LimitVelocityByStuckSurface(ref RigidBodyData body)
		{
		}

		private void ChangeStuckInSurfaceState(IPrimitiveModel<bool> isStuckInSurfaceModel, CarStateTickDataModel carStateTickData, bool isPartialPrediction, bool value)
		{
		}
	}
}
