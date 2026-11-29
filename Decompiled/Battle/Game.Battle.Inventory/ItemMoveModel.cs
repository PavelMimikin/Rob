namespace Game.Battle.Inventory;

public class ItemMoveModel
{
	public bool HasNewInput => false;

	public IItemAction NewInput { get; set; }

	public void Clear()
	{
	}
}
