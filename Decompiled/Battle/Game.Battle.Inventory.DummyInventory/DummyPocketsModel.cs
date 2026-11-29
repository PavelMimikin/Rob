using Models.Models.PocketSlotModel;
using Models.Models.PocketSlotsModel;
using Models.Models.PocketsModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory.DummyInventory;

public class DummyPocketsModel : IPocketsModel
{
	public int StartPocketsCount { get; set; }

	public int Count { get; set; }

	public IPocketSlotsModel Slots { get; }

	public void Set(IPocketsModel pockets)
	{
	}

	public bool TryGetSlot(PocketSlotDescription slot, out IPocketSlotModel model)
	{
		model = null;
		return false;
	}

	private bool IsSlotInBelt(PocketSlotDescription slot)
	{
		return false;
	}
}
