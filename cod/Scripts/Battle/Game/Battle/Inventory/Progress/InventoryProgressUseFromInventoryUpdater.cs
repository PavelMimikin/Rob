using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.Player;

namespace Game.Battle.Inventory.Progress
{
	public class InventoryProgressUseFromInventoryUpdater : IUpdater
	{
		private readonly INow _now;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public InventoryProgressUseFromInventoryUpdater(INow now, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateProgress(PlayerEntityModel player)
		{
		}

		private void UpdateSource(PlayerEntityModel player)
		{
		}

		private void UpdateTarget(PlayerEntityModel player)
		{
		}
	}
}
