using Game.Battle.Inventory;
using Game.Global.UI;

namespace Game.Battle;

public class InventoryItemTooltipContext : ITooltipContext
{
	public IItemMoveContext Context { get; }

	public InventoryItemTooltipContext(IItemMoveContext context)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
