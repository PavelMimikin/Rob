using Models.Data;
using Models.Models.EquipSlotModel;
using Models.Models.InventoryItemModel;
using Models.Models.PocketSlotModel;
using Models.Models.PocketSlotsModel;
using Models.References.Inventory;

namespace Models.Models.PocketsModel;

public class PocketsModel : IPocketsModel
{
	private readonly IInventoryItemModel _beltItemModel;

	private readonly int _startPocketsCount;

	private InventoryItemDescription BeltItem => null;

	public int StartPocketsCount => 0;

	private int AdditionalSlotsCount => 0;

	public int Count => 0;

	public IPocketSlotsModel Slots { get; }

	public PocketsModel(PocketsData data, IEquipSlotModel beltSlotModel, int startPocketsCount)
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
