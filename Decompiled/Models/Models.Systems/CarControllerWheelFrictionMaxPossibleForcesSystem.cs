using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;

namespace Models.Systems;

public class CarControllerWheelFrictionMaxPossibleForcesSystem : System<(int id, VehicleSleepTickDataModel sleepTickData, (VehicleWheelGroundTickDataModel, VehicleWheelLoadTickDataModel, CarWheelFrictionTickDataModel)[] wheels)>
{
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

	private readonly IPhysicsDebugModel _physicsDebugModel;

	private readonly float _invDt;

	public CarControllerWheelFrictionMaxPossibleForcesSystem(float tickDeltaTime, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
