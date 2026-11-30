using System.Runtime.CompilerServices;
using Models.Models.PhysicsBodies;
using Models.Physics.BroadPhase.Utils;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.BroadPhase.BroadPhaseCallbacks
{
	public class ShooterBroadPhaseCallback : IBroadPhaseCallback
	{
		private readonly PhysicsBodiesModel _physicsBodiesModel;

		public ShooterBroadPhaseCallback(PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public void HandleContact(PhysicsBodyId bodyId1, int bodyType1, PhysicsBodyId bodyId2, int bodyType2, BroadPhaseContactInfo result)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsSet(int userType, int flag)
		{
			return false;
		}
	}
}
