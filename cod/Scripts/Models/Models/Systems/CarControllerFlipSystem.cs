using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarSteering;
using Models.Models.CarSteeringSettings;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.TickDataModels.Car;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;
using Models.Physics.RigidBodies.Data;
using Models.References.Car;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"bodyId", "carDescription", "steering", "steeringSettings", "sleepTickData", "carStateTickData", "isAvailableToFlipModel", "wheels", "isPartialPrediction", null,
		null
	})]
	public class CarControllerFlipSystem : System<ValueTuple<PhysicsBodyId, CarDescription, CarSteeringModel, CarSteeringSettingsModel, VehicleSleepTickDataModel, CarStateTickDataModel, IPrimitiveModel<bool>, ValueTuple<VehicleWheelGroundTickDataModel[], bool>>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly float _tickDeltaTime;

		public CarControllerFlipSystem(PhysicsSceneModel physicsSceneModel, float tickDeltaTime)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private bool IsCarAvailableForFlip(ref RigidBodyData body, VehicleWheelGroundTickDataModel[] wheels, CarDescription carDescription)
		{
			return false;
		}

		private bool IsCarVelocitiesAvailableForFlip(ref RigidBodyData body, CarDescription carDescription)
		{
			return false;
		}
	}
}
