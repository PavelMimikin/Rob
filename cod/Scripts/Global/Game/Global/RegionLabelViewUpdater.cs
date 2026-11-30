using Core;
using Core.Pool;
using Core.Updater;
using Models.Models.UserRegion;
using Network.Connection;
using UI.Ping;

namespace Game.Global
{
	public class RegionLabelViewUpdater : IUpdater
	{
		private readonly SwitchRealmDialogView _view;

		private readonly PingViewDescriptions _pingViewDescriptions;

		private readonly IRoomConnection _regionUser;

		private readonly IUpdater _pointerButtonDelayInputUpdater;

		private readonly IUpdater _openTooltipMiniOnTriggerUpdater;

		private int _lastPing;

		public RegionLabelViewUpdater(SwitchRealmDialogView view, UserRegionModel userRegionModel, RegionNamesViewDescription regionNamesViewDescription, PingViewDescriptions pingViewDescriptions, SwitchRealmLocalization localization, GlobalModel globalModel, UpdaterPool updaterPool, IRoomConnection regionUser, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void UpdatePing()
		{
		}
	}
}
