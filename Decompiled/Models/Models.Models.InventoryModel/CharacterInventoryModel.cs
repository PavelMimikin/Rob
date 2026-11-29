using Models.Data;
using Models.Models.EquipSlotModel;

namespace Models.Models.InventoryModel;

public class CharacterInventoryModel : InventoryModel
{
	private readonly IEquipSlotModel _backpackSlotModel;

	private readonly int _startLinesCount;

	public override int LinesCount => 0;

	private int AdditionalLinesCount => 0;

	public CharacterInventoryModel(InventoryData data, IEquipSlotModel backpackSlotModel, int startLinesCount)
		: base(null, null)
	{
	}
}
