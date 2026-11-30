using Core.Updater;
using Framework.Core.Now;
using Game.Global.UI.SideMenu.Dialog.View;
using Models.Models.Vip;

namespace Game.Global.UI.SideMenu.Dialog.Updaters
{
	public class SideMenuVipPlateUpdater : IUpdater
	{
		private readonly VipModel _vipModel;

		private readonly INow _now;

		private readonly SideMenuDialogView _view;

		private bool _isVipActive;

		public SideMenuVipPlateUpdater(VipModel vipModel, INow now, SideMenuDialogView view)
		{
		}

		public void Update()
		{
		}

		private void UpdateIsVipActive(bool isVipActive)
		{
		}

		private void UpdateTimerText()
		{
		}
	}
}
