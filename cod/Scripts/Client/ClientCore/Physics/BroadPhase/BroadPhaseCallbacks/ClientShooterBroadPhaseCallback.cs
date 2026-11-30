using ClientCore.Models.PredictionWorldEntitiesModel;
using Models.Models.PhysicsBodies;
using Models.Physics.BroadPhase.BroadPhaseCallbacks;
using Models.Physics.BroadPhase.Utils;
using Models.Physics.PhysicsBodies;

namespace ClientCore.Physics.BroadPhase.BroadPhaseCallbacks
{
	public class ClientShooterBroadPhaseCallback : IBroadPhaseCallback
	{
		private readonly IBroadPhaseCallback _baseCallback;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly IPredictionWorldEntitiesModel _predictionWorldEntitiesModel;

		public ClientShooterBroadPhaseCallback(IBroadPhaseCallback baseCallback, PhysicsBodiesModel physicsBodiesModel, IPredictionWorldEntitiesModel predictionWorldEntitiesModel)
		{
		}

		public void HandleContact(PhysicsBodyId bodyId1, int bodyType1, PhysicsBodyId bodyId2, int bodyType2, BroadPhaseContactInfo result)
		{
		}
	}
}
