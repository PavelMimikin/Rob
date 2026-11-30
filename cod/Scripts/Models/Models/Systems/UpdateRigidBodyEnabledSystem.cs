using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.RigidBodyEnabledModel;
using Models.Physics.PhysicsBodies;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "rigidBodyEnabledModel" })]
	public class UpdateRigidBodyEnabledSystem : System<ValueTuple<PhysicsBodyId, IRigidBodyEnabledModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public UpdateRigidBodyEnabledSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
