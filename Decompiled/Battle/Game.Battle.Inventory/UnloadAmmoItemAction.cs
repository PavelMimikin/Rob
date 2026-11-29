namespace Game.Battle.Inventory;

public readonly struct UnloadAmmoItemAction : IItemAction
{
	public IItemMoveContext From { get; } = null;

	public UnloadAmmoItemAction(IItemMoveContext from)
	{
	}
}
