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

namespace Models.Systems;

public class CarControllerWheelMovementDataSystem : System<(int id, PhysicsBodyId bodyId, CarSteeringModel steering, CarDescription carDescription, VehicleTransformTickDataModel transformTickData, VehicleSleepTickDataModel sleepTickData, (VehicleWheelDescription wheelDescription, VehicleWheelLinkTickDataModel wheelLinkTickData, VehicleWheelGroundTickDataModel wheelGroundTickData, CarWheelFrictionTickDataModel wheelFrictionTickData)[] wheels)>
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
