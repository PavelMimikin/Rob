using Core.Updater;
using Framework.Core.Now;

namespace Game.Global.PoliceReinforcementInvitePopup
{
	public class PoliceReinforcementInvitePopupViewUpdater : IUpdater
	{
		private readonly PoliceReinforcementInvitePopupView _popupView;

		private readonly PoliceReinforcementInvitePopupModel _popupModel;

		private readonly INow _now;

		private readonly long _startTs;

		public PoliceReinforcementInvitePopupViewUpdater(PoliceReinforcementInvitePopupView popupView, PoliceReinforcementInvitePopupModel popupModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
