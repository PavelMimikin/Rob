using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.SafeClosePanel;
using Models.Models.SafeDoor;

namespace Game.Battle.Entities.SafeDoor.ClosePanel
{
	public class SafeClosePanelUpdater : IStoppedUpdater
	{
		private readonly IStoppedUpdater _updater;

		public SafeClosePanelUpdater(GlobalModel globalModel, BattleModel battleModel, SafeDoorModel safeDoorModel, SafeClosePanelModel safeClosePanelModel, ITargetSubsystem targetSubsystem, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}
	}
}
