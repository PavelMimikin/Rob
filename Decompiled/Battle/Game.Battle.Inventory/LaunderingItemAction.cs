namespace Game.Battle.Inventory;

public class LaunderingItemAction : IItemAction
{
	public IItemMoveContext From { get; }

	public int ToEntityId { get; }

	public LaunderingItemAction(IItemMoveContext from, int toEntityId)
	{
	}
}
