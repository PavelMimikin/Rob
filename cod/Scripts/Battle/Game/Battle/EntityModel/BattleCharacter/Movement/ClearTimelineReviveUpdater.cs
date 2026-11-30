using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Rotation;
using Models.Models.BattleCharacterStateModel;

namespace Game.Battle.EntityModel.BattleCharacter.Movement
{
	public class ClearTimelineReviveUpdater : IUpdater
	{
		private readonly MovementTimeline _movementTimeline;

		private readonly RotationTimeline _lookRotationTimeline;

		private readonly RotationTimeline _rotationTimeline;

		private readonly IBattleCharacterStateModel _stateModel;

		private BattleCharacterState _oldState;

		public ClearTimelineReviveUpdater(MovementTimeline movementTimeline, RotationTimeline lookRotationTimeline, RotationTimeline rotationTimeline, IBattleCharacterStateModel stateModel)
		{
		}

		public void Update()
		{
		}
	}
}
