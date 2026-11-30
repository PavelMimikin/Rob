using Core.Updater;
using Framework.Core.Now;
using Game.Global.ModalDialog;
using Models.Models.UserRegion;

namespace Game.Global.RegionSwitch
{
	public class RegionSwitchConfirmButtonCooldownUpdater : IUpdater
	{
		private readonly ModalDialogData _modalDialogData;

		private readonly UserRegionModel _userRegionModel;

		private readonly INow _now;

		public RegionSwitchConfirmButtonCooldownUpdater(ModalDialogData modalDialogData, UserRegionModel userRegionModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
