using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.HelicopterWheel;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "transformTickData", "linksTickData", "wheels", "wheel", "wheelLinkTickData" })]
	public class HelicopterControllerPreparePhysicsForSubTickSystem : System<ValueTuple<PhysicsBodyId, VehicleTransformTickDataModel, VehicleLinksTickDataModel, ValueTuple<HelicopterWheelModel, VehicleWheelLinkTickDataModel>[]>>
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
}
