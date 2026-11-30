using System.Collections.Generic;
using Models.Physics.PhysicsBodies;

namespace Models.Models.DoorPhysicsBodies
{
	public class DoorPhysicsBodiesModel
	{
		private readonly List<PhysicsBodyId> _colliderBodies;

		private readonly Dictionary<PhysicsBodyId, int> _breakableColliderBodyToIndex;

		private readonly Dictionary<int, PhysicsBodyId> _breakableColliderIndexToBody;

		public int CollidersCount
		{
			get
			{
				return 0;
			}
		}

		public IEnumerable<PhysicsBodyId> CollidersBodies
		{
			get
			{
				return null;
			}
		}

		public int BreakableCollidersCount
		{
			get
			{
				return 0;
			}
		}

		public IEnumerable<PhysicsBodyId> BreakableCollidersBodies
		{
			get
			{
				return null;
			}
		}

		public DoorPhysicsBodiesModel(List<PhysicsBodyId> colliderBodies, Dictionary<PhysicsBodyId, int> breakableColliderBodyToIndex, Dictionary<int, PhysicsBodyId> breakableColliderIndexToBody)
		{
		}

		public bool TryGetBreakableColliderBodyByIndex(int index, out PhysicsBodyId bodyId)
		{
			bodyId = default(PhysicsBodyId);
			return false;
		}

		public bool TryGetBreakableColliderIndexByBody(PhysicsBodyId bodyId, out int index)
		{
			index = default(int);
			return false;
		}
	}
}
