using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.Models.InventorySlotsModel;
using Models.Models.Roulette;
using Models.References.Inventory;

namespace Game.Battle.CollectionDialog;

public class ChipsInventoryModel : IInventoryModel
{
	public CharacterRouletteRewardModel Model { get; }

	public IInventorySlotsModel Slots { get; }

	public InventoryCellsSizeDescription Description => null;

	public int LinesCount => 0;

	public int TakeOnlyLinesCount => 0;

	public ChipsInventoryModel(CharacterRouletteRewardModel model)
	{
	}

	public bool TryGetSlot(InventorySlotDescription slot, out IInventorySlotModel slotModel)
	{
		slotModel = null;
		return false;
	}
}
