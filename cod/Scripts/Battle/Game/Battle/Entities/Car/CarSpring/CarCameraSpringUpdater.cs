using ClientCore.Models.VehiclesCollisionsModel;
using Core.Updater;
using Game.Battle.Car;
using Game.Battle.Entities.Player.LandingCameraShake;
using Game.Battle.EntityModel.Car;
using Game.Battle.EntityModel.Player;
using UnityEngine;

namespace Game.Battle.Entities.Car.CarSpring
{
	public class CarCameraSpringUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IVehiclesCollisionsModel _vehiclesCollisionsModel;

		private readonly CarLandingCameraShakeModel _carLandingCameraShakeModel;

		private readonly PlayerEntityModel _playerEntityModel;

		private readonly CarViewDescriptions _carViewDescriptions;

		private readonly Transform _springTarget;

		private readonly Transform _target;

		private Vector3 _inertia;

		private CarCameraSettings _cameraSettings;

		private Vector3? _lastVelocity;

		private bool _isCarOnGround;

		private float _lastSpeed;

		public CarCameraSpringUpdater(Transform springTarget, Transform target, IBattleEntitiesModel battleEntitiesModel, IVehiclesCollisionsModel vehiclesCollisionsModel, CarLandingCameraShakeModel carLandingCameraShakeModel, PlayerEntityModel playerEntityModel, BattleScreenView battleScreenView, CarViewDescriptions carViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private void UpdateInertia()
		{
		}

		private bool TryGetCollisionNormal(CarEntityModel carEntityModel, out Vector3 collisionNormal)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			collisionNormal = default(Vector3);
			return false;
		}

		private Vector3 GetDeltaInertia()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
