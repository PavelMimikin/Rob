using Core.Updater;
using Game.Battle.VendorTree.Models;
using Game.Global.UI.Map;

namespace Game.Battle.VendorTree
{
	public class VendorTreeZoomUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public VendorTreeZoomUpdater(VendorTreeDialogModel model, VendorTreeDialogView dialogView, VendorTreeViewContext viewContext, MapViewDescription zoomViewDescription)
		{
		}

		public void Update()
		{
		}
	}
}
