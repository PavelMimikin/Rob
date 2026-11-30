using ClientCore.Time;
using Core.Updater;
using Game.Battle.Entities.Player.ProlongedActions;
using Game.Battle.EntityModel.Player;
using Models.Models.WorldEntities;
using Models.Prediction.BattleInput;
using UnityEngine;

namespace Game.Battle.Player
{
	public class InterruptProgressActionInputUpdater : IUpdater
	{
		private readonly float _interruptionDotMinThreshold;

		private readonly PlayerMovementInputModel _playerMovementInput;

		private readonly BattleInputModel _battleInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly TimeModel _time;

		private readonly ProlongedActionProcessModel _prolongedActionProcessModel;

		private bool _isActive;

		private bool _isProlongedActionInterrupted;

		private bool _isStopped;

		private Vector2 _initialMoveDirection;

		public InterruptProgressActionInputUpdater(PlayerMovementInputModel playerMovementInput, BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel, TimeModel time, ProlongedActionProcessModel prolongedActionProcessModel)
		{
		}

		public void Update()
		{
		}

		private bool IsActionInProgress(bool isEmotionActive)
		{
			return false;
		}

		private bool HasProgressActionInput()
		{
			return false;
		}

		private bool IsDirectionChanged()
		{
			return false;
		}

		private bool BecomingRobberOrChangeCopEquipInsideCar()
		{
			return false;
		}

		private bool CheckLoot()
		{
			return false;
		}
	}
}
