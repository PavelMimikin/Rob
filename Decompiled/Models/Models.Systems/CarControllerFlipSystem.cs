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

namespace Models.Systems;

public class CarControllerFlipSystem : System<(PhysicsBodyId bodyId, CarDescription carDescription, CarSteeringModel steering, CarSteeringSettingsModel steeringSettings, VehicleSleepTickDataModel sleepTickData, CarStateTickDataModel carStateTickData, IPrimitiveModel<bool> isAvailableToFlipModel, VehicleWheelGroundTickDataModel[] wheels, bool isPartialPrediction)>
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
