using ClientCore.Time;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Models.Prediction.BattleInput;
using UnityEngine;

namespace Game.Battle.Inputs
{
	public class ManualShotInputUpdater : IStoppedUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TimeModel _timeModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly ShotIntentionModel _shotIntentionModel;

		private readonly ShotParamsModel _shotParamsModel;

		private bool _isManualShotFired;

		private long _playerNowTs;

		private long _currentTickStartTs;

		private Vector3 _currentLookDirection;

		private Vector3 _currentTickStartLookDirection;

		private Vector3 _previousTickStartLookDirection;

		public ManualShotInputUpdater(BattleModel battle)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}

		private void UpdateRuntimeData()
		{
		}

		private void SetShotParams()
		{
		}

		private void SetInput()
		{
		}
	}
}
