using System.Collections.Generic;
using Models.Models.MetalDetector;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;

namespace Models.Models.MetalDetectorDestroy
{
	public class MetalDetectorDestroyModel
	{
		private readonly MetalDetectorModel _metalDetectorModel;

		private readonly List<PhysicsBodyId> _colliderBodyIds;

		public MetalDetectorDestroyModel(MetalDetectorModel metalDetectorModel, List<PhysicsBodyId> colliderBodyIds)
		{
		}

		public void Destroy(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}
	}
}
