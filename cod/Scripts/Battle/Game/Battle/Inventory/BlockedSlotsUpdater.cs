using ClientCore.Time;
using Core.Updater;

namespace Game.Battle.Inventory
{
	public class BlockedSlotsUpdater : IUpdater
	{
		private readonly BlockedSlotsModel _blockedSlotsModel;

		private readonly TimeModel _timeModel;

		public BlockedSlotsUpdater(BlockedSlotsModel blockedSlotsModel, TimeModel timeModel)
		{
		}

		public void Update()
		{
		}
	}
}
