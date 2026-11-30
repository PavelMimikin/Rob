using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Physics.PhysicsBodies;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "gravityForce", "sleepTickData" })]
	public class PhysicsGravitySystem : System<ValueTuple<PhysicsBodyId, Vector3, VehicleSleepTickDataModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public PhysicsGravitySystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
