using Core.Updater;
using Models.References.Location;

namespace Game.Realm.Map.InfoPanel
{
	public class InfoPanelLocationViewUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly RealmInfoModuleView _view;

		private readonly LocationDescription _locationDescription;

		public InfoPanelLocationViewUpdater(RealmModel realmModel, RealmInfoModuleView view, LocationDescription locationDescription)
		{
		}

		public void Update()
		{
		}
	}
}
