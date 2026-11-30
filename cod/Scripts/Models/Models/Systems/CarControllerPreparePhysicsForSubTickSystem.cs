using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;
using Models.References.Vehicle;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "transformTickData", "linksTickData", "wheels", "wheelDescription", "wheelLinkTickData" })]
	public class CarControllerPreparePhysicsForSubTickSystem : System<ValueTuple<PhysicsBodyId, VehicleTransformTickDataModel, VehicleLinksTickDataModel, ValueTuple<VehicleWheelDescription, VehicleWheelLinkTickDataModel>[]>>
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
}
