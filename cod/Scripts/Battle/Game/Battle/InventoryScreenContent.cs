using Content.ContentWrappers;
using Game.Battle.Inventory;
using Game.Battle.Inventory.Reveal.Views;
using Game.Battle.Inventory.Slot;
using Game.Battle.Laptop.ShopBuy;
using Game.Global.UI;
using UI;
using UI.Paginator;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle
{
	public class InventoryScreenContent : ScriptableObject, ISerializationCallbackReceiver
	{
		[Header("Views")]
		[SerializeField]
		private AssetReference _inventoryCellsItemView;

		[SerializeField]
		private AssetReference _traderCardView;

		[SerializeField]
		private AssetReference _dragItemView;

		[SerializeField]
		private AssetReference _inventoryItemAmmoView;

		[SerializeField]
		private AssetReference _inventoryItemCountView;

		[SerializeField]
		private AssetReference _inventoryItemCostView;

		[SerializeField]
		private AssetReference _inventoryItemDurabilityView;

		[SerializeField]
		private AssetReference _inventoryItemCollectionView;

		[SerializeField]
		private AssetReference _inventoryItemCumulativeView;

		[SerializeField]
		private AssetReference _inventoryItemCollectableView;

		[SerializeField]
		private AssetReference _inventoryItemArmorView;

		[SerializeField]
		private AssetReference _inventoryEquipItemArmorView;

		[SerializeField]
		private AssetReference _restrictedShadowView;

		[SerializeField]
		private AssetReference _dirtyCashIncomeView;

		[SerializeField]
		private AssetReference _cooldownView;

		[SerializeField]
		private AssetReference _pageIndicatorView;

		[SerializeField]
		private AssetReference _inventoryCellsRevealView;

		[Header("Settings")]
		[field: SerializeField]
		[field: Tooltip("Угол в градусках драга предмета инвентаря, при котором будет производиться скролл инвентаря в приоритете, а не драг предмета")]
		public float AngleToScrollCellsInPriory { get; private set; }

		public PooledLoadedComponentContent<InventoryCellsItemView> InventoryCellsItemView { get; private set; }

		public PooledLoadedComponentContent<TraderCardView> TraderCardView { get; private set; }

		public LoadedComponentContent<DragItemView> DragItemView { get; private set; }

		public PooledLoadedComponentContent<InventoryItemAmmoView> InventoryItemAmmoView { get; private set; }

		public PooledLoadedComponentContent<InventoryItemCountView> InventoryItemCountView { get; private set; }

		public PooledLoadedComponentContent<InventoryItemCostView> InventoryItemCostView { get; private set; }

		public PooledLoadedComponentContent<InventoryItemDurabilityView> InventoryItemDurabilityView { get; private set; }

		public PooledLoadedComponentContent<InventoryItemCollectionView> InventoryItemCollectionView { get; private set; }

		public PooledLoadedComponentContent<InventoryItemCumulativeView> InventoryItemCumulativeView { get; private set; }

		public PooledLoadedComponentContent<Transform> InventoryItemCollectableView { get; private set; }

		public PooledLoadedComponentContent<SegmentedHealthBarView> InventoryItemArmorView { get; private set; }

		public PooledLoadedComponentContent<SegmentedHealthBarView> InventoryEquipItemArmorView { get; private set; }

		public PooledLoadedComponentContent<Transform> RestrictedShadowView { get; private set; }

		public PooledLoadedComponentContent<ResourcePopupView> DirtyCashIncomeView { get; private set; }

		public PooledLoadedComponentContent<CooldownInventoryItemView> CooldownView { get; private set; }

		public LoadedComponentContent<PageIndicatorView> InventoryPageIndicatorView { get; private set; }

		public PooledLoadedComponentContent<InventoryCellsRevealView> InventoryCellsRevealView { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
