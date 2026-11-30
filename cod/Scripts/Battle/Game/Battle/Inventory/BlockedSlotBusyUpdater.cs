using Core.Pool;
using Core.Updater;

namespace Game.Battle.Inventory
{
	public class BlockedSlotBusyUpdater : UpdaterPoolItem, IUpdater
	{
		private IItemMoveContext _itemMoveContext;

		private BlockedSlotsModel _blockedSlotsModel;

		private InventoryIntention _inventoryIntention;

		private bool _isBlock;

		public BlockedSlotBusyUpdater Init(BattleModel battleModel, IItemMoveContext itemMoveContext)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void TryDispose()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
