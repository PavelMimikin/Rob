using System;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;
using Models.References.Vehicle;

namespace Models.Systems;

public class CarControllerPreparePhysicsForSubTickSystem : System<(PhysicsBodyId bodyId, VehicleTransformTickDataModel transformTickData, VehicleLinksTickDataModel linksTickData, (VehicleWheelDescription wheelDescription, VehicleWheelLinkTickDataModel wheelLinkTickData)[] wheels)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	public CarControllerPreparePhysicsForSubTickSystem(PhysicsSceneModel physicsSceneModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private void CalculateLinksDirection(Span<float> transformMatrix, VehicleLinksTickDataModel linksTickData)
	{
	}

	private void CalculateWheelLink(VehicleWheelDescription wheelDescription, Span<float> transformMatrix, VehicleWheelLinkTickDataModel wheelLinkTickData)
	{
	}
}
