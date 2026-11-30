using AK.Wwise;
using Core;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using UnityEngine;

namespace Game.Battle.VehicleDopplerEffect
{
	public class VehicleDopplerUpdater : LODUpdater
	{
		private const float _soundWaveSpeed = 343f;

		private const float _noDoppler = 1f;

		private const float _smoothFactor = 0.05f;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly SetMovementModel _vehicleMovementModel;

		private readonly int _vehicleEntityId;

		private readonly GameObject _vehicleSoundEmitter;

		private readonly RTPC _dopplerRtpc;

		private Vector3 _lastPlayerPosition;

		private Vector3 _lastPlayerVelocity;

		private Vector3 _playerDampVelocity;

		private Vector3 _lastVehiclePosition;

		private Vector3 _lastVehicleVelocity;

		private Vector3 _vehicleDampVelocity;

		public VehicleDopplerUpdater(IBattleEntitiesModel battleEntitiesModel, SetMovementModel vehicleMovementModel, int vehicleEntityId, GameObject vehicleSoundEmitter, RTPC dopplerRtpc, IRegisterDisposable registerDisposable)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}

		private Vector3 GetVelocity(Vector3 previousVelocity, Vector3 previousFramePosition, Vector3 currentPosition, ref Vector3 smoothDampVelocity, out bool isStationary)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			isStationary = default(bool);
			return default(Vector3);
		}
	}
}
