using System.Collections.Generic;
using Models.Models.ArchitectTable;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.Utils.Data.Colliders;

namespace Models.Models.ArchitectTableInitialize
{
	public class ArchitectTableInitializeModel
	{
		private readonly ArchitectTableModel _model;

		private readonly HashSet<PhysicsBodyId> _interactIgnoreRigidBodies;

		private readonly CollidersIdData _collidersIdData;

		public ArchitectTableInitializeModel(ArchitectTableModel model, HashSet<PhysicsBodyId> interactIgnoreRigidBodies, CollidersIdData collidersIdData)
		{
		}

		public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel)
		{
		}
	}
}
