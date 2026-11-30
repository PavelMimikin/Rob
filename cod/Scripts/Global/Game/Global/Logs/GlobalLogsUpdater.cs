using Core.Updater;
using GameStates;

namespace Game.Global.Logs
{
	public class GlobalLogsUpdater : IUpdater
	{
		private readonly IUpdater[] _updaters;

		public GlobalLogsUpdater(GlobalModel globalModel, AuthorizationInfo authorizationInfo)
		{
		}

		public void Update()
		{
		}
	}
}
