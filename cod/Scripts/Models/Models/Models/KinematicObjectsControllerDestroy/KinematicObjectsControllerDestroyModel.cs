using System.Collections.Generic;
using Models.Models.DamageZone;
using Models.Models.KinematicObject;
using Models.Models.KinematicObjectsController;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;

namespace Models.Models.KinematicObjectsControllerDestroy
{
	public class KinematicObjectsControllerDestroyModel
	{
		private readonly KinematicObjectsControllerModel _model;

		private readonly List<KinematicObjectModel> _kinematicObjects;

		private readonly Dictionary<PhysicsBodyId, KinematicObjectModel> _bodyIdToKinematicObject;

		private readonly HashSet<PhysicsBodyId> _interactIgnoreBodiesContainer;

		private readonly Dictionary<int, DamageZoneModel> _kinematicObjectIndexToDamageZone;

		public KinematicObjectsControllerDestroyModel(KinematicObjectsControllerModel model, List<KinematicObjectModel> kinematicObjects, Dictionary<PhysicsBodyId, KinematicObjectModel> bodyIdToKinematicObject, HashSet<PhysicsBodyId> interactIgnoreBodiesContainer, Dictionary<int, DamageZoneModel> kinematicObjectIndexToDamageZone)
		{
		}

		public void DestroyLocation(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public void DestroyPlot(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private void DestroyCommon(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}
	}
}
