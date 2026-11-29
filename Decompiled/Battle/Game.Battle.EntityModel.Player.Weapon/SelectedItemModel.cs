using Models.References.Inventory;

namespace Game.Battle.EntityModel.Player.Weapon;

public class SelectedItemModel
{
	public enum State
	{
		None,
		TakingOut
	}

	public InventoryItemDescription SelectedItem { get; set; }

	public float Progress { get; set; }

	public long TakeTime { get; set; }

	public State TakingState { get; set; }
}
