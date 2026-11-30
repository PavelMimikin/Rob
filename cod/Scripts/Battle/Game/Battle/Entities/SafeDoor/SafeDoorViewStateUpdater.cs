using Core.Updater;
using Game.Battle.EntityModel.SafeDoor;
using Models.Models.SafeDoor;

namespace Game.Battle.Entities.SafeDoor
{
	public class SafeDoorViewStateUpdater : IStoppedUpdater
	{
		private readonly SafeDoorView _view;

		private readonly SafeDoorModel _safeDoorModel;

		public SafeDoorViewStateUpdater(SafeDoorView view, SafeDoorModel safeDoorModel)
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
