using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.DamageZone;
using Models.Models.DescriptionModel;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.References.DamageZone;
using Models.Utils.Data.Colliders;

namespace Models.Models.DamageZoneInitialize
{
	public class DamageZoneInitializeModel
	{
		private readonly DamageZoneModel _model;

		private readonly DescriptionModel<DamageZoneDescription> _descriptionModel;

		public DamageZoneInitializeModel(DamageZoneModel model, DescriptionModel<DamageZoneDescription> descriptionModel)
		{
		}

		public void InitializeStatic(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, DamageZoneDescription description, [In][IsReadOnly] ref Vector3 parentPosition, [In][IsReadOnly] ref Quaternion parentOrientation)
		{
		}

		public void InitializeKinematic(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, DamageZoneDescription description, [In][IsReadOnly] ref Vector3 parentPosition, [In][IsReadOnly] ref Quaternion parentOrientation)
		{
		}

		private void InitializePhysicsBodies(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, CollidersIdData collidersIdData)
		{
		}
	}
}
