using ClientCore.Time;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Inputs;
using Models.Models.BattleCharacter;

namespace Game.Battle.Entities.BattleCharacter.Shoot
{
	public class PlayerFireModelUpdater : IUpdater
	{
		private readonly TimeModel _timeModel;

		private readonly ShotIntentionModel _shotIntentionModel;

		private readonly BattleCharacterModel _serverModel;

		private readonly PlayerClientModel _clientModel;

		private bool _isClientFiring;

		private bool _isServerFiring;

		private bool _isPredictivelyStopped;

		private long _startFiringTs;

		private long _currentShotIndexEndTs;

		private long _predictivelyStoppedShotEndTs;

		private int _shotIndex;

		public PlayerFireModelUpdater(TimeModel timeModel, ShotIntentionModel shotIntentionModel, BattleCharacterModel serverModel, PlayerClientModel clientModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateFiringStates()
		{
		}

		private void PredictFiringStop()
		{
		}

		private void SetStopPrediction(bool isStopped, long shotEndTs = 0L)
		{
		}

		private void UpdateClientFireModel()
		{
		}
	}
}
