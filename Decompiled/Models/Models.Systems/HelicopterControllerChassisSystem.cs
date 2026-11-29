using System;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.HelicopterChassisSettings;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Helicopter.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;
using Models.References.Helicopter;

namespace Models.Systems;

public class HelicopterControllerChassisSystem : System<(PhysicsBodyId bodyId, VehicleTransformTickDataModel transformTickData, VehicleLinksTickDataModel linksTickData, HelicopterDescription description, HelicopterChassisSettingsModel chassisSettings, VehicleSleepTickDataModel sleepTickData, (VehicleWheelSuspensionTickDataModel suspension, VehicleWheelLinkTickDataModel link, VehicleWheelGroundTickDataModel ground, HelicopterWheelFrictionTickDataModel friction, VehicleWheelLoadTickDataModel load)[] wheels)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	private readonly float _invDt;

	private readonly float[] _floatData;

	public HelicopterControllerChassisSystem(PhysicsSceneModel physicsSceneModel, float tickDeltaTime)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private bool IsAtLeastOneWheelTouchGround((VehicleWheelSuspensionTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, HelicopterWheelFrictionTickDataModel, VehicleWheelLoadTickDataModel)[] wheels)
	{
		return false;
	}

	private void CalculateGroundSurface(Span<float> transformMatrix, (VehicleWheelSuspensionTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, HelicopterWheelFrictionTickDataModel, VehicleWheelLoadTickDataModel)[] wheels)
	{
	}

	private void CalculateFrictionForces(PhysicsBodyId bodyId, Span<float> transformMatrix, VehicleLinksTickDataModel linksTickData, HelicopterDescription description, HelicopterChassisSettingsModel chassisSettings, (VehicleWheelSuspensionTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, HelicopterWheelFrictionTickDataModel, VehicleWheelLoadTickDataModel)[] wheels)
	{
	}

	private void ApplyFrictionForces(PhysicsBodyId bodyId, (VehicleWheelSuspensionTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, HelicopterWheelFrictionTickDataModel, VehicleWheelLoadTickDataModel)[] wheels)
	{
	}
}
