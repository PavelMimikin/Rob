using ClientCore.Time;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.EntityModel.BattleCharacter.Rotation;

namespace Game.Battle.EntityModel.Car
{
	public class ClearCarTimelinesUpdater : IUpdater
	{
		private const long TicksToKeep = 8L;

		private readonly MovementTimeline _movementTimeline;

		private readonly RotationTimeline _rotationTimeline;

		private readonly TimeModel _time;

		public ClearCarTimelinesUpdater(MovementTimeline movementTimeline, RotationTimeline rotationTimeline, TimeModel time)
		{
		}

		public void Update()
		{
		}
	}
}
