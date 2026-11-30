using Core.Updater;
using Game.Global.ModalDialog;

namespace Game.Global
{
	public class SwitchRealmSearchResetUpdater : IUpdater
	{
		private readonly ModalInputFieldModel _searchRealmInputModel;

		private readonly SwitchRealmDialogModel _switchRealmDialog;

		private readonly RealmsInfoModel _realmsInfo;

		public SwitchRealmSearchResetUpdater(ModalInputFieldModel searchRealmInputModel, SwitchRealmDialogModel switchRealmDialog, RealmsInfoModel realmsInfo)
		{
		}

		public void Update()
		{
		}
	}
}
