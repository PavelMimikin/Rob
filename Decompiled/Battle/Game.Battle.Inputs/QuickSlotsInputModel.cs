using Models.References.Inventory;

namespace Game.Battle.Inputs;

public class QuickSlotsInputModel
{
	public InputModel WeaponSlot0 { get; }

	public InputModel WeaponSlot1 { get; }

	public InputModel PocketSlot0 { get; }

	public InputModel PocketSlot1 { get; }

	public InputModel PocketSlot2 { get; }

	public InputModel PocketSlot3 { get; }

	public InputModel ToggleSlot { get; }

	public QuickSlotDescription AutoSelectedQuickSlot { get; set; }
}
