using Game.Battle.Inventory;
using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryItemModel;
using Models.References;

namespace Game.Battle.EntityModel.VehicleBench;

public class HelicopterBenchItemMoveContext : IItemMoveContext
{
	public int EntityId => 0;

	public HelicopterBenchSlotModel SlotModel { get; }

	public PlotHelicopterSlotDescription SlotDescription => null;

	public IInventoryItemModel ItemModel { get; }

	public IRevealContainerModel RevealContainerModel => null;

	public bool Revealed => false;

	public int Count => 0;

	public int Ammo => 0;

	public int Durability => 0;

	public int CumulativePoints => 0;

	public HelicopterBenchItemMoveContext(HelicopterBenchSlotModel slotModel)
	{
	}
}
