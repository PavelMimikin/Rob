using System;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.HelicopterWheel;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;

namespace Models.Systems;

public class HelicopterControllerPreparePhysicsForSubTickSystem : System<(PhysicsBodyId bodyId, VehicleTransformTickDataModel transformTickData, VehicleLinksTickDataModel linksTickData, (HelicopterWheelModel wheel, VehicleWheelLinkTickDataModel wheelLinkTickData)[] wheels)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	public HelicopterControllerPreparePhysicsForSubTickSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private void CalculateLinksDirection(Span<float> transformMatrix, VehicleLinksTickDataModel linksTickData)
	{
	}

	private void CalculateWheelLink(HelicopterWheelModel wheel, Span<float> transformMatrix, VehicleWheelLinkTickDataModel wheelLinkTickData)
	{
	}
}
