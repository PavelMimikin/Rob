using System.Collections.Generic;
using System.Numerics;
using Models.Models.MetalDetector;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;

namespace Models.Models.MetalDetectorInitialize
{
	public class MetalDetectorInitializeModel
	{
		private readonly MetalDetectorModel _metalDetectorModel;

		private readonly List<PhysicsBodyId> _colliderBodyIds;

		public MetalDetectorInitializeModel(MetalDetectorModel metalDetectorModel, List<PhysicsBodyId> colliderBodyIds)
		{
		}

		public void Initialize(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private static PhysicsBodyId PhysicsCreateTrigger(PhysicsSceneModel physicsSceneModel, Vector3 size, Vector3 position, Quaternion rotation)
		{
			return default(PhysicsBodyId);
		}
	}
}
