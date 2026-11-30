using ClientCore.Time;
using Core.Updater;

namespace Game.Battle.Inventory
{
	public class BlockedEntitiesUpdater : IUpdater
	{
		private readonly BlockedEntitiesModel _blockedEntitesModel;

		private readonly TimeModel _timeModel;

		public BlockedEntitiesUpdater(BlockedEntitiesModel blockedEntitesModel, TimeModel timeModel)
		{
		}

		public void Update()
		{
		}
	}
}
