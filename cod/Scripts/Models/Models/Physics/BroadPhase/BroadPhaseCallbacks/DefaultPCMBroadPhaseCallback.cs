using Models.Physics.BroadPhase.Utils;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.BroadPhase.BroadPhaseCallbacks
{
	public class DefaultPCMBroadPhaseCallback : IBroadPhaseCallback
	{
		public void HandleContact(PhysicsBodyId bodyId1, int bodyType1, PhysicsBodyId bodyId2, int bodyType2, BroadPhaseContactInfo result)
		{
		}
	}
}
