using System.Collections.Generic;
using Models.Physics.PhysicsBodies;

namespace ClientCore.Models.VehiclesCollisionsModel
{
	public interface IVehicleCollisionsWithBreakableCollidersModel
	{
		HashSet<PhysicsBodyId>.Enumerator GetEnumerator();

		void AddBreakableColliderCollision(PhysicsBodyId bodyId);

		void Clear();
	}
}
