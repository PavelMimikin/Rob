using Core.Updater;
using Game.Battle.Entities.Vehicles.Models;
using Models.Models.BattleCharacterStateModel;
using Models.Models.InVehicle;
using UnityEngine;

namespace Game.Battle.Entities.Player.Updaters
{
	public class PlayerFollowVehicleCameraPositionUpdater : IUpdater
	{
		private readonly IBattleCharacterStateModel _state;

		private readonly InVehicleModel _inVehicleModel;

		private readonly VehiclesClientModel _vehiclesModel;

		private readonly Transform _cameraFollowVehicle;

		private BattleCharacterState _oldState;

		private Vector3 _oldPositionVehicle;

		private Vector3 _localPositionOfVehicleCameraAfterWarp;

		private Matrix4x4 _rotationBeforeLeavingVehicle;

		public PlayerFollowVehicleCameraPositionUpdater(IBattleCharacterStateModel state, InVehicleModel inVehicleModel, VehiclesClientModel vehiclesModel, Transform cameraFollowVehicle)
		{
		}

		public void Update()
		{
		}

		private Vector3 GetVehiclePivotPosition()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private Matrix4x4 GetRotation(Transform transform)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Matrix4x4);
		}
	}
}
