using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsEntitySubStepSnapshots;

namespace Models.Systems
{
	public class PhysicsEntitySubStepSnapshotsClearSystem : System<PhysicsEntitySubStepSnapshotsModel>
	{
		protected override void Tick(ITick tick)
		{
		}

		public PhysicsEntitySubStepSnapshotsClearSystem()
			: base(0)
		{
		}
	}
}
