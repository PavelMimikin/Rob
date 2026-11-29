namespace Game.Battle.Inventory;

public class InventorySelectedModel
{
	public IItemMoveContext ItemContext { get; private set; }

	public bool NeedHighlightItem { get; set; }

	public bool HasItemContext => false;

	public void SetItemContext(IItemMoveContext item)
	{
	}

	public void ClearItemContext()
	{
	}
}
