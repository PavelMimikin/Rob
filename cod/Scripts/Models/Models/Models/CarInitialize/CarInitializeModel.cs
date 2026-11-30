using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.Car;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Vehicle;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References.Car;

namespace Models.Models.CarInitialize
{
	public class CarInitializeModel
	{
		private readonly CarModel _model;

		public CarInitializeModel(CarModel model)
		{
		}

		public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, [In][IsReadOnly] ref Vector3 pivotPosition, [In][IsReadOnly] ref Quaternion pivotOrientation)
		{
		}

		private PhysicsBodyId InitializePhysicsBody(PhysicsSceneModel physicsSceneModel, [In][IsReadOnly] ref Vector3 centerOfMassPosition, [In][IsReadOnly] ref Quaternion centerOfMassOrientation, CarDescription description)
		{
			return default(PhysicsBodyId);
		}

		private VehicleModel BuildVehicle()
		{
			return null;
		}
	}
}
