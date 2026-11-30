using Core.Updater;
using Game.Battle.Target;

namespace Game.Battle.Logs
{
	public class BattleLogsUpdater : IUpdater
	{
		private readonly IUpdater[] _updaters;

		public BattleLogsUpdater(BattleModel battleModel, TargetSubsystemFilters targetSubsystems, TargetSubsystemFilters targetVehicleSubsystems)
		{
		}

		public void Update()
		{
		}
	}
}
