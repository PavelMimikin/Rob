using Models.Physics.BroadPhase.Data;
using Models.Physics.Collections.Data;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.BroadPhase.BroadPhaseContacts
{
	public interface IBroadPhaseContacts
	{
		int Add(PhysicsLinkedListData<BroadPhaseContactData> data, PhysicsBodyId bodyId1, PhysicsBodyId bodyId2, int flags);

		void Remove(PhysicsLinkedListData<BroadPhaseContactData> data, int contactId);
	}
}
