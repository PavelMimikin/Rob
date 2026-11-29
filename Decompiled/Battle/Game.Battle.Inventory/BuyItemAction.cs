namespace Game.Battle.Inventory;

public readonly struct BuyItemAction : IItemAction
{
	public TraderItemMoveContext From { get; } = null;

	public IItemMoveContext To { get; } = null;

	public int Count { get; } = 0;

	public int TotalPrice { get; } = 0;

	public BuyItemAction(TraderItemMoveContext from, IItemMoveContext to, int count, int totalPrice)
	{
	}
}
