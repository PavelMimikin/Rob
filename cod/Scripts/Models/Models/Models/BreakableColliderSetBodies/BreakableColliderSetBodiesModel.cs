using System.Collections.Generic;
using Models.Physics.PhysicsBodies;

namespace Models.Models.BreakableColliderSetBodies
{
	public class BreakableColliderSetBodiesModel
	{
		private readonly Dictionary<PhysicsBodyId, int> _bodyToIndex;

		private readonly Dictionary<int, PhysicsBodyId> _indexToBody;

		public int GetIndexByBody(PhysicsBodyId bodyId)
		{
			return 0;
		}

		public bool TryGetIndexByBody(PhysicsBodyId bodyId, out int index)
		{
			index = default(int);
			return false;
		}

		public PhysicsBodyId GetBodyByIndex(int index)
		{
			return default(PhysicsBodyId);
		}

		public bool TryGetBodyByIndex(int index, out PhysicsBodyId bodyId)
		{
			bodyId = default(PhysicsBodyId);
			return false;
		}

		public void Add(PhysicsBodyId bodyId, int index)
		{
		}

		public void Remove(PhysicsBodyId bodyId)
		{
		}
	}
}
