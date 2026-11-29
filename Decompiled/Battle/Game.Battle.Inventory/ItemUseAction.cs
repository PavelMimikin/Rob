namespace Game.Battle.Inventory;

public class ItemUseAction : IUseItemAction
{
	public IItemMoveContext From { get; }

	public ItemUseAction(IItemMoveContext from)
	{
	}
}
