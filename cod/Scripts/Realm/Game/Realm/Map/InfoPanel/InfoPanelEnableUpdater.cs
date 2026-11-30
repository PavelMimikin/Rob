using Core.Updater;
using Game.Global;
using Game.Realm.Map.InfoPanel.Model;

namespace Game.Realm.Map.InfoPanel
{
	public class InfoPanelEnableUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly InfoPanelDialogModel _infoPanelDialogModel;

		public InfoPanelEnableUpdater(GlobalModel globalModel, InfoPanelDialogModel infoPanelDialogModel)
		{
		}

		public void Update()
		{
		}

		private bool IsEnabled()
		{
			return false;
		}
	}
}
