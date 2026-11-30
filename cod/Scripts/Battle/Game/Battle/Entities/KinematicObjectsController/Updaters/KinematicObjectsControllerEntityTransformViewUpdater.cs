using Core.Updater;
using Game.Battle.Entities.KinematicObjectsController.Models;
using Game.Battle.Entities.KinematicObjectsController.Views;
using Models.References.KinematicObject;

namespace Game.Battle.Entities.KinematicObjectsController.Updaters
{
	public class KinematicObjectsControllerEntityTransformViewUpdater : IStoppedUpdater
	{
		private readonly KinematicObjectsControllerDescription _description;

		private readonly KinematicObjectsControllerClientModel _clientModel;

		private readonly KinematicObjectsControllerView _view;

		public KinematicObjectsControllerEntityTransformViewUpdater(KinematicObjectsControllerDescription description, KinematicObjectsControllerClientModel clientModel, KinematicObjectsControllerView view)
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
