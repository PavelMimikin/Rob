using Core.Updater;
using Game.Battle.Target;

namespace Game.Targets
{
	public class TargetUpdater : IUpdater
	{
		private readonly TargetSubsystemFilters _filters;

		private readonly TargetModel _targetModel;

		private bool _wasEnabled;

		public TargetUpdater(TargetModel targetModel, TargetSubsystemFilters filters)
		{
		}

		public void Update()
		{
		}
	}
}
