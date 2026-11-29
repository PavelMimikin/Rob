namespace Game.Battle.Inventory;

public readonly struct MoveItemAction : IItemAction
{
	public IItemMoveContext From { get; } = null;

	public IItemMoveContext To { get; } = null;

	public int Count { get; } = 0;

	public MoveItemAction(IItemMoveContext from, IItemMoveContext to, int count)
	{
	}
}
