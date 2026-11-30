using Core.Updater;
using Game.Common;
using Game.Global.ModalDialog;
using Game.Global.Models;

namespace Game.Global.PopupNotificationDialog
{
	public class VehicleNotificationDialogModelUpdater : IUpdater
	{
		private readonly RegionUserModel _regionUserModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private bool _isActive;

		public VehicleNotificationDialogModelUpdater(RegionUserModel regionUserModel, ModalDialogModel modalDialogModel, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private void OpenTrunkClearingDialog()
		{
		}
	}
}
