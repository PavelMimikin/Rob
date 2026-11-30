using Models.Models.DamageZone;
using Models.Models.DescriptionModel;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.References.DamageZone;

namespace Models.Models.DamageZoneDestroy
{
	public class DamageZoneDestroyModel
	{
		private readonly DamageZoneModel _model;

		private readonly DescriptionModel<DamageZoneDescription> _descriptionModel;

		public DamageZoneDestroyModel(DamageZoneModel model, DescriptionModel<DamageZoneDescription> descriptionModel)
		{
		}

		public void DestroyStatic(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public void DestroyKinematic(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private void DestroyPhysicsBodies(PhysicsBodiesModel physicsBodiesModel)
		{
		}
	}
}
