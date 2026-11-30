using Models.Physics.BroadPhase.Data;
using Models.Physics.Collections.Data;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.BroadPhase.BroadPhaseContacts
{
	public class BroadPhaseContacts : IBroadPhaseContacts
	{
		private const int _nullPointer = -1;

		public int Add(PhysicsLinkedListData<BroadPhaseContactData> data, PhysicsBodyId bodyId1, PhysicsBodyId bodyId2, int flags)
		{
			return 0;
		}

		public void Remove(PhysicsLinkedListData<BroadPhaseContactData> data, int contactId)
		{
		}
	}
}
