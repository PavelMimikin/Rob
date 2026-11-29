using Models.References.Inventory;

namespace Game.Global.UI;

public class SimpleInventoryItemTooltipContext : ITooltipContext
{
	public InventoryItemDescription Description { get; }

	public bool HideInventoryItemCost { get; }

	public SimpleInventoryItemTooltipContext(InventoryItemDescription description, bool hideInventoryItemCost = false)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
