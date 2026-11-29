using System.Numerics;
using Models.Models.Car;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Vehicle;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References.Car;

namespace Models.Models.CarInitialize;

public class CarInitializeModel
{
	private readonly CarModel _model;

	public CarInitializeModel(CarModel model)
	{
	}

	public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, in Vector3 pivotPosition, in Quaternion pivotOrientation)
	{
	}

	private PhysicsBodyId InitializePhysicsBody(PhysicsSceneModel physicsSceneModel, in Vector3 centerOfMassPosition, in Quaternion centerOfMassOrientation, CarDescription description)
	{
		return default;
	}

	private VehicleModel BuildVehicle()
	{
		return null;
	}
}
