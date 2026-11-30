using System.Collections.Generic;
using Models.Physics.PhysicsBodies;

namespace ClientCore.Models.VehiclesCollisionsModel
{
	public class VehicleCollisionsWithBreakableCollidersModel : IVehicleCollisionsWithBreakableCollidersModel
	{
		private readonly HashSet<PhysicsBodyId> _breakableColliderBodyIds;

		public HashSet<PhysicsBodyId>.Enumerator GetEnumerator()
		{
			return default(HashSet<PhysicsBodyId>.Enumerator);
		}

		public void AddBreakableColliderCollision(PhysicsBodyId bodyId)
		{
		}

		public void Clear()
		{
		}
	}
}
