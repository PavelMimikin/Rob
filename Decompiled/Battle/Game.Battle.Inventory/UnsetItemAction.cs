namespace Game.Battle.Inventory;

public readonly struct UnsetItemAction : IItemAction
{
	public IItemMoveContext From { get; } = null;

	public UnsetItemAction(IItemMoveContext from)
	{
	}
}
