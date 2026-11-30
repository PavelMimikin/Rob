using Core.Updater;
using Utils.UiState;

namespace Game.Realm.Map.InfoPanel.Updater.Module
{
	public class InfoPanelLocationStateUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly EnumStateElement<LocationCity> _location;

		public InfoPanelLocationStateUpdater(RealmModel realmModel, EnumStateElement<LocationCity> location)
		{
		}

		public void Update()
		{
		}
	}
}
