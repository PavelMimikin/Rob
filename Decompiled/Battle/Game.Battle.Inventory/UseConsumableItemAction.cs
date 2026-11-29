namespace Game.Battle.Inventory;

public readonly struct UseConsumableItemAction : IItemAction
{
	public IItemMoveContext From { get; } = null;

	public int InventoryEntityId { get; } = 0;

	public UseConsumableItemAction(IItemMoveContext from, int inventoryEntityId)
	{
	}
}
