using Framework.Core.Now;
using Game.Battle.Builder;
using Game.Battle.CarUpgrades;
using Game.Battle.EntityModel.VehicleBench;
using Game.Battle.Inventory.ConsumableItem;
using Game.Battle.Inventory.HighlightedItems;
using Game.Battle.Inventory.RestrictedCells;
using Game.Battle.ShopSplit;

namespace Game.Battle.Inventory;

public class InventoryModels
{
	public IItemMoveContext ItemMoveContext;

	public InventoryDragAndDropModel InventoryDragAndDropModel { get; }

	public UseItemDragAndDropModel UseItemDragAndDropViewModel { get; }

	public HighlightedItemsModel HighlightedItemsModel { get; }

	public InventorySelectedModel InventorySelectedModel { get; }

	public ItemMoveModel ItemMoveModel { get; }

	public ConsumableItemSoundModel ConsumableItemSoundModel { get; }

	public UnsetItemMoveModel UnsetItemMoveModel { get; }

	public RestrictedCellsModel RestrictedCellsModel { get; }

	public ItemSplitModel ItemSplitModel { get; }

	public ShopSplitModel ShopSplitModel { get; }

	public DraggableItemsModel DraggableItemsModel { get; }

	public ClickableItemsModel ClickableItemsModel { get; }

	public HoverableSlotsModel HoverableSlotsModel { get; }

	public ScrollableItemsModel ScrollableItemsModel { get; }

	public InventoryDialogTabsModel InventoryDialogTabsModel { get; }

	public BuilderSlotsModel BuilderSlotsModel { get; set; }

	public CarUpgradesSlotModel CarUpgradesSlotModel { get; set; }

	public CarBenchSlotsModel CarBenchSlotsModel { get; set; }

	public HelicopterBenchSlotsModel HelicopterBenchSlotsModel { get; set; }

	public INow Now { get; }

	public InventoryModels(INow now)
	{
	}
}
