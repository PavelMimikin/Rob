using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsEntitySubStepSnapshots;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "subStepSnapshots" })]
	public class PhysicsEntitySubStepSnapshotsBeforeSubTickSystem : System<ValueTuple<PhysicsBodyId, PhysicsEntitySubStepSnapshotsModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public PhysicsEntitySubStepSnapshotsBeforeSubTickSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
