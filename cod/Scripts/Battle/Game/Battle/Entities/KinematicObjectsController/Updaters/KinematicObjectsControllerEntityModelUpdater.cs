using ClientCore.Time;
using Core.Updater;
using Game.Battle.Entities.KinematicObjectsController.Models;
using Models.References.Location;

namespace Game.Battle.Entities.KinematicObjectsController.Updaters
{
	public class KinematicObjectsControllerEntityModelUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public KinematicObjectsControllerEntityModelUpdater(KinematicObjectsControllerEntityModel entityModel, TimeModel timeModel, IBattleEntitiesModel battleEntitiesModel, LocationDescription locationDescription)
		{
		}

		public void Update()
		{
		}
	}
}
