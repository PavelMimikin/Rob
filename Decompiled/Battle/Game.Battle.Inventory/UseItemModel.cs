namespace Game.Battle.Inventory;

public class UseItemModel
{
	public bool HasNewInput => false;

	public IUseItemAction NewInput { get; set; }

	public void Clear()
	{
	}
}
