using Core.Pool;
using Core.Updater;
using Game.Battle.DirtyCash;
using Game.Battle.Inventory;
using Game.Global;
using Models.Models.Realm;
using Models.References.VendorTree;

namespace Game.Battle.Laptop.ShopBuy
{
	public class TraderCardStateUpdater : UpdaterPoolItem, IUpdater
	{
		private BattleModel _battleModel;

		private GlobalModel _globalModel;

		private TraderItemMoveContext _itemMoveContext;

		private TraderCardView _view;

		private BlockedSlotsModel _blockedSlotsModel;

		private BlockedSlotsModel _buyBlockedSlotsModel;

		private InventoryDragAndDropModel _dragAndDropModel;

		private DirtyCashModel _dirtyCashModel;

		private RealmVersion _realmVersion;

		private TraderCardState? _state;

		private bool? _isDraggable;

		private VendorTreeNodeDescription _unlockPriceNode;

		private bool? _hasEnoughPrice;

		public TraderCardStateUpdater Init(BattleModel battleModel, GlobalModel globalModel, TraderItemMoveContext itemMoveContext, TraderCardView view)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateUnlockPrice(VendorTreeNodeDescription node)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
