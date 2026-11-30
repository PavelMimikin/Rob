using ClientCore.Time;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Rotation;

namespace Game.Battle.EntityModel.BattleCharacter.Movement
{
	public class ClearTimelineUpdater : IUpdater
	{
		private const long TicksToKeep = 8L;

		private readonly MovementTimeline _movementTimeline;

		private readonly RotationTimeline _lookRotationTimeline;

		private readonly RotationTimeline _rotationTimeline;

		private readonly TimeModel _time;

		public ClearTimelineUpdater(MovementTimeline movementTimeline, RotationTimeline lookRotationTimeline, RotationTimeline rotationTimeline, TimeModel time)
		{
		}

		public void Update()
		{
		}
	}
}
