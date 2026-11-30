using Core.Updater;
using Game.Battle.EntityModel.Door;

namespace Game.Battle.Entities.Door.Updaters
{
	public class DisableDoorCollisionVsCameraDuringAnimationUpdater : IStoppedUpdater
	{
		private readonly DoorEntityView _view;

		private bool _wasPlaying;

		public DisableDoorCollisionVsCameraDuringAnimationUpdater(DoorEntityView view)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}
	}
}
