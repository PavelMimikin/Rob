using System.Numerics;
using Models.Models.DescriptionModel;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.WaterZone;
using Models.Models.WorldEntities;
using Models.References.Water;

namespace Models.Models.WaterZoneInitialize;

public class WaterZoneInitializeModel
{
	private readonly WaterZoneModel _model;

	private readonly DescriptionModel<WaterZoneEntityDescription> _descriptionModel;

	public WaterZoneInitializeModel(WaterZoneModel model, DescriptionModel<WaterZoneEntityDescription> descriptionModel)
	{
	}

	public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, WaterZoneEntityDescription description, in Vector3 parentPosition, in Quaternion parentOrientation)
	{
	}

	private void InitializePhysics(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WaterZoneEntityDescription description, in Vector3 parentPosition, in Quaternion parentOrientation)
	{
	}

	private void InitializeModel(WorldEntitiesModel worldEntitiesModel)
	{
	}
}
