using Core.Updater;
using Game.Battle.EntityModel.Door;
using Models.Models.Door;
using Models.References.Door;

namespace Game.Battle.Entities.Door.Updaters
{
	public class DoorOpenCloseAnimationUpdater : IStoppedUpdater
	{
		private readonly DoorModel _doorModel;

		private readonly DoorEntityView _view;

		private DoorStateDescription _wasState;

		public DoorOpenCloseAnimationUpdater(DoorModel doorModel, DoorEntityView view)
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
