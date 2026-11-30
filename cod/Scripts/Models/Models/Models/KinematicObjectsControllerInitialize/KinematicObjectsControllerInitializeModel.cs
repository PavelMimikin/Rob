using System.Collections.Generic;
using Models.Models.DamageZone;
using Models.Models.KinematicObject;
using Models.Models.KinematicObjectsController;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References;
using Models.References.KinematicObject;

namespace Models.Models.KinematicObjectsControllerInitialize
{
	public class KinematicObjectsControllerInitializeModel
	{
		private readonly KinematicObjectsControllerModel _model;

		private readonly List<KinematicObjectModel> _kinematicObjects;

		private readonly Dictionary<PhysicsBodyId, KinematicObjectModel> _bodyIdToKinematicObject;

		private readonly HashSet<PhysicsBodyId> _interactIgnoreBodiesContainer;

		private readonly Dictionary<int, DamageZoneModel> _kinematicObjectIndexToDamageZone;

		public KinematicObjectsControllerInitializeModel(KinematicObjectsControllerModel model, List<KinematicObjectModel> kinematicObjects, Dictionary<PhysicsBodyId, KinematicObjectModel> bodyIdToKinematicObject, HashSet<PhysicsBodyId> interactIgnoreBodiesContainer, Dictionary<int, DamageZoneModel> kinematicObjectIndexToDamageZone)
		{
		}

		public void InitializeLocation(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, KinematicObjectMovementStateDescription state)
		{
		}

		public void InitializePlot(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, PlotSlotDescription plotSlotDescription, KinematicObjectMovementStateDescription state)
		{
		}

		private void InitializeCommon(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, KinematicObjectMovementStateDescription state)
		{
		}
	}
}
