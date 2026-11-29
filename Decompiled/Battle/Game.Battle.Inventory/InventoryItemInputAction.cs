namespace Game.Battle.Inventory;

public class InventoryItemInputAction : IUseItemAction
{
	public IItemMoveContext From { get; }

	public IItemMoveContext To { get; }

	public InventoryItemInputAction(IItemMoveContext from, IItemMoveContext to)
	{
	}
}
