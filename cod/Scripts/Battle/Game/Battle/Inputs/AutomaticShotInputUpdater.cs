using ClientCore.Time;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Models.Prediction.BattleInput;
using UnityEngine;

namespace Game.Battle.Inputs
{
	public class AutomaticShotInputUpdater : IStoppedUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TimeModel _timeModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly ShotIntentionModel _shotIntentionModel;

		private readonly ShotParamsModel _shotParamsModel;

		private long _playerNowTs;

		private long _currentTickStartTs;

		private long _previousTickStartTs;

		private Vector3 _currentLookDirection;

		private Vector3 _currentTickStartLookDirection;

		private Vector3 _previousTickStartLookDirection;

		public AutomaticShotInputUpdater(BattleModel battle)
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

		private bool CanFollowPreviousShot(long shotEndTs)
		{
			return false;
		}

		private void SetInput()
		{
		}
	}
}
