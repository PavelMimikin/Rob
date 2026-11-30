using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarSteering;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;
using Models.References.Car;
using Models.References.Vehicle;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"id", "bodyId", "steering", "carDescription", "transformTickData", "sleepTickData", "wheels", "wheelDescription", "wheelLinkTickData", "wheelGroundTickData",
		"wheelFrictionTickData"
	})]
	public class CarControllerWheelMovementDataSystem : System<ValueTuple<int, PhysicsBodyId, CarSteeringModel, CarDescription, VehicleTransformTickDataModel, VehicleSleepTickDataModel, ValueTuple<VehicleWheelDescription, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, CarWheelFrictionTickDataModel>[]>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		private readonly float[] _floatData;

		public CarControllerWheelMovementDataSystem(PhysicsSceneModel physicsSceneModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private float CalculateWheelSteeringAngleForWheel(float carSteeringAngle, bool isForwardWheel, bool isLeftWheel, CarDescription carDescription)
		{
			return 0f;
		}
	}
}
