using System.Collections.Generic;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;

namespace Models.Models.PhysicsAwakeObserver
{
	public class PhysicsAwakeObserverModel
	{
		private readonly HashSet<PhysicsBodyId> _bakedBodies;

		private readonly HashSet<PhysicsBodyId> _runtimeBodies;

		public int ObserveBodiesCount
		{
			get
			{
				return 0;
			}
		}

		public bool IsObserveBody(PhysicsBodyId bodyId)
		{
			return false;
		}

		public void StartObserve(PhysicsBodyId bodyId)
		{
		}

		public void Clear()
		{
		}

		public bool IsMustAwake(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
			return false;
		}
	}
}
