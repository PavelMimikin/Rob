using Core;
using Core.Updater;
using Game.Global;
using Game.Targets;

namespace Game.Battle.Entities.WindowBlinds
{
	public class WindowBlindsEntityViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public WindowBlindsEntityViewUpdater(WindowBlindsEntityModel windowBlindsEntityModel, WindowBlindsView view, bool shouldSetupTargetActions, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent content, IRegisterDisposable registerDisposable, ITargetSubsystem targetSubsystem)
		{
		}

		public void Update()
		{
		}
	}
}
