using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.VehicleTransform;
using Models.Models.WorldTickData;
using Models.Physics.PhysicsBodies;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "bodyId", "transform" })]
	public class UpdateVehicleTransformFromPhysicsSceneSystem : System<ValueTuple<int, PhysicsBodyId, VehicleTransformModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly WorldTickData _worldTickData;

		private readonly float _eps;

		public UpdateVehicleTransformFromPhysicsSceneSystem(PhysicsSceneModel physicsSceneModel, WorldTickData worldTickData, float eps)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
