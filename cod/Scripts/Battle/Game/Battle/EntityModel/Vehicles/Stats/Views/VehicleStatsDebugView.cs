using Game.Battle.Entities.Vehicles.Models;
using Game.Battle.Entities.Vehicles.Stats.Models;
using Models.Models.PhysicsScene;
using Models.Models.Vehicle;
using UnityEngine;

namespace Game.Battle.EntityModel.Vehicles.Stats.Views
{
	public class VehicleStatsDebugView : MonoBehaviour
	{
		private class VehicleDataContext
		{
			public Vector3 DeadReckoningCenterOfMassWorldPosition;

			public Quaternion DeadReckoningCenterOfMassWorldOrientation;

			public Vector3 DeadReckoningPivotWorldPosition;

			public Quaternion DeadReckoningPivotWorldOrientation;

			public Vector3 DeadReckoningBasisX;

			public Vector3 DeadReckoningBasisY;

			public Vector3 DeadReckoningBasisZ;
		}

		[SerializeField]
		private GameObject _gameObject;

		private VehicleClientModel _clientModel;

		private VehicleModel _serverModel;

		private bool _isEnabled;

		private PhysicsSceneModel _physicsSceneModel;

		private VehicleStatsDebugDrawType _debugDrawType;

		private readonly VehicleDataContext _vehicleDataContext;

		private void Start()
		{
		}

		public void SetEnabled(bool value)
		{
		}

		public void SetPhysicsSceneModel(PhysicsSceneModel physicsSceneModel)
		{
		}

		public void SetVehicle(VehicleClientModel clientModel, VehicleModel serverModel)
		{
		}

		public void SetDebugDrawType(VehicleStatsDebugDrawType debugDrawType)
		{
		}
	}
}
