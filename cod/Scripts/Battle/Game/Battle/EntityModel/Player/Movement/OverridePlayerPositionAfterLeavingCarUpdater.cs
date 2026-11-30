using ClientCore.Time;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Models.Models.BattleCharacterStateModel;
using Models.Models.TransformModel;

namespace Game.Battle.EntityModel.Player.Movement
{
	public class OverridePlayerPositionAfterLeavingCarUpdater : IUpdater
	{
		private enum Stage
		{
			None = 0,
			Warp = 1,
			Reinterpolate = 2
		}

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly SetMovementModel _setMovement;

		private readonly ITransformModel _transform;

		private readonly TimeModel _timeModel;

		private long _tickStartTs;

		private bool _next;

		private Stage _stage;

		private BattleCharacterState _oldState;

		private MovementData _p1;

		private MovementData _p2;

		public OverridePlayerPositionAfterLeavingCarUpdater(IBattleCharacterStateModel stateModel, SetMovementModel setMovement, ITransformModel transform, TimeModel timeModel)
		{
		}

		public void Update()
		{
		}

		private void UpdatePosition()
		{
		}

		private void UpdateStage()
		{
		}
	}
}
