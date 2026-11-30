using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;

namespace Models.Models.InteractEntity
{
	public interface IInteractEntityModel
	{
		HashSet<PhysicsBodyId> Bodies { get; }

		Vector3 GetPosition();

		bool CheckInteractArea(Vector3 position);
	}
}
