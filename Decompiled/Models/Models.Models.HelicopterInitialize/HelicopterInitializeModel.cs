using System.Numerics;
using Models.Models.Helicopter;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Vehicle;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References.Helicopter;

namespace Models.Models.HelicopterInitialize;

public class HelicopterInitializeModel
{
	private readonly HelicopterModel _model;

	public HelicopterInitializeModel(HelicopterModel model)
	{
	}

	public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, in Vector3 pivotPosition, in Quaternion pivotOrientation)
	{
	}

	private PhysicsBodyId InitializePhysicsBody(PhysicsSceneModel physicsSceneModel, in Vector3 centerOfMassPosition, in Quaternion centerOfMassOrientation, HelicopterDescription description)
	{
		return default;
	}

	private VehicleModel BuildVehicle()
	{
		return null;
	}
}
