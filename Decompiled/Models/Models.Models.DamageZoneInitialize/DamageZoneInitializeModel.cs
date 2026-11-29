using System.Numerics;
using Models.Models.DamageZone;
using Models.Models.DescriptionModel;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.References.DamageZone;
using Models.Utils.Data.Colliders;

namespace Models.Models.DamageZoneInitialize;

public class DamageZoneInitializeModel
{
	private readonly DamageZoneModel _model;

	private readonly DescriptionModel<DamageZoneDescription> _descriptionModel;

	public DamageZoneInitializeModel(DamageZoneModel model, DescriptionModel<DamageZoneDescription> descriptionModel)
	{
	}

	public void InitializeStatic(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, DamageZoneDescription description, in Vector3 parentPosition, in Quaternion parentOrientation)
	{
	}

	public void InitializeKinematic(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, DamageZoneDescription description, in Vector3 parentPosition, in Quaternion parentOrientation)
	{
	}

	private void InitializePhysicsBodies(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, CollidersIdData collidersIdData)
	{
	}
}
