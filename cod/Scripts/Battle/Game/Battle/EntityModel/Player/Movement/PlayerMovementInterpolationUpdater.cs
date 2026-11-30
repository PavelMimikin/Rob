using ClientCore.Time;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Models.Models.TransformModel;

namespace Game.Battle.EntityModel.Player.Movement
{
	public class PlayerMovementInterpolationUpdater : IUpdater
	{
		private readonly MovementTimeline _movementTimeline;

		private readonly ITransformModel _transform;

		private readonly SetMovementModel _setMovement;

		private readonly TimeModel _time;

		private long _tickIndex;

		private long _oldTs;

		public PlayerMovementInterpolationUpdater(ITransformModel transform, SetMovementModel setMovement, MovementTimeline movementTimeline, TimeModel time)
		{
		}

		public void Update()
		{
		}
	}
}
