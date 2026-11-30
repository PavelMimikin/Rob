using System.Runtime.CompilerServices;
using Framework.Core.Now;
using Game.Battle.Builder;
using Game.Battle.CarUpgrades;
using Game.Battle.EntityModel.VehicleBench;
using Game.Battle.Inventory.ConsumableItem;
using Game.Battle.Inventory.HighlightedItems;
using Game.Battle.Inventory.RestrictedCells;
using Game.Battle.ShopSplit;

namespace Game.Battle.Inventory
{
	public class InventoryModels
	{
		[CompilerGenerated]
		private readonly InventoryDragAndDropModel _003CInventoryDragAndDropModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UseItemDragAndDropModel _003CUseItemDragAndDropViewModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HighlightedItemsModel _003CHighlightedItemsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventorySelectedModel _003CInventorySelectedModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ItemMoveModel _003CItemMoveModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ConsumableItemSoundModel _003CConsumableItemSoundModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnsetItemMoveModel _003CUnsetItemMoveModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RestrictedCellsModel _003CRestrictedCellsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ItemSplitModel _003CItemSplitModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShopSplitModel _003CShopSplitModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DraggableItemsModel _003CDraggableItemsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClickableItemsModel _003CClickableItemsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HoverableSlotsModel _003CHoverableSlotsModel_003Ek__BackingField;

		public IItemMoveContext ItemMoveContext;

		[CompilerGenerated]
		private readonly ScrollableItemsModel _003CScrollableItemsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryDialogTabsModel _003CInventoryDialogTabsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly INow _003CNow_003Ek__BackingField;

		public InventoryDragAndDropModel InventoryDragAndDropModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryDragAndDropModel_003Ek__BackingField;
			}
		}

		public UseItemDragAndDropModel UseItemDragAndDropViewModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUseItemDragAndDropViewModel_003Ek__BackingField;
			}
		}

		public HighlightedItemsModel HighlightedItemsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CHighlightedItemsModel_003Ek__BackingField;
			}
		}

		public InventorySelectedModel InventorySelectedModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventorySelectedModel_003Ek__BackingField;
			}
		}

		public ItemMoveModel ItemMoveModel
		{
			[CompilerGenerated]
			get
			{
				return _003CItemMoveModel_003Ek__BackingField;
			}
		}

		public ConsumableItemSoundModel ConsumableItemSoundModel
		{
			[CompilerGenerated]
			get
			{
				return _003CConsumableItemSoundModel_003Ek__BackingField;
			}
		}

		public UnsetItemMoveModel UnsetItemMoveModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUnsetItemMoveModel_003Ek__BackingField;
			}
		}

		public RestrictedCellsModel RestrictedCellsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRestrictedCellsModel_003Ek__BackingField;
			}
		}

		public ItemSplitModel ItemSplitModel
		{
			[CompilerGenerated]
			get
			{
				return _003CItemSplitModel_003Ek__BackingField;
			}
		}

		public ShopSplitModel ShopSplitModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShopSplitModel_003Ek__BackingField;
			}
		}

		public DraggableItemsModel DraggableItemsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDraggableItemsModel_003Ek__BackingField;
			}
		}

		public ClickableItemsModel ClickableItemsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClickableItemsModel_003Ek__BackingField;
			}
		}

		public HoverableSlotsModel HoverableSlotsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CHoverableSlotsModel_003Ek__BackingField;
			}
		}

		public ScrollableItemsModel ScrollableItemsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CScrollableItemsModel_003Ek__BackingField;
			}
		}

		public InventoryDialogTabsModel InventoryDialogTabsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryDialogTabsModel_003Ek__BackingField;
			}
		}

		public BuilderSlotsModel BuilderSlotsModel { get; set; }

		public CarUpgradesSlotModel CarUpgradesSlotModel { get; set; }

		public CarBenchSlotsModel CarBenchSlotsModel { get; set; }

		public HelicopterBenchSlotsModel HelicopterBenchSlotsModel { get; set; }

		public INow Now
		{
			[CompilerGenerated]
			get
			{
				return _003CNow_003Ek__BackingField;
			}
		}

		public InventoryModels(INow now)
		{
		}
	}
}
