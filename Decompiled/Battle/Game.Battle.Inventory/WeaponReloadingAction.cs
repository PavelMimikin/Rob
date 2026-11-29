namespace Game.Battle.Inventory;

public class WeaponReloadingAction : IUseItemAction
{
	public IItemMoveContext From { get; }

	public IItemMoveContext To { get; }

	public WeaponReloadingAction(IItemMoveContext from, IItemMoveContext to)
	{
	}
}
