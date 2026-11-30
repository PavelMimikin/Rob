using System.Collections.Generic;
using Models.Models.Door;
using Models.Models.PhysicsBodies;
using Models.Models.WindowBlinds;
using Models.Physics.PhysicsBodies;

namespace Models.Models.WindowBlindsAffectedColliders
{
	public class WindowBlindsAffectedCollidersModel
	{
		private readonly WindowBlindsModel _model;

		private readonly List<PhysicsBodyId> _bodies;

		public WindowBlindsAffectedCollidersModel(WindowBlindsModel model)
		{
		}

		public void AddDoor(PhysicsBodiesModel physicsBodiesModel, DoorModel door)
		{
		}

		public void AddCollider(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId)
		{
		}

		public void Clear(PhysicsBodiesModel physicsBodiesModel)
		{
		}
	}
}
