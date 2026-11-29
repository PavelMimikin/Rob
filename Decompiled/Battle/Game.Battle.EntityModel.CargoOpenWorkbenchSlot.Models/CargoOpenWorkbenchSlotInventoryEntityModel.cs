using Models.Models.CargoOpenWorkbenchSlotEntityInventory;

namespace Game.Battle.EntityModel.CargoOpenWorkbenchSlot.Models;

public class CargoOpenWorkbenchSlotInventoryEntityModel : EntityModel
{
	public CargoOpenWorkbenchSlotEntityInventoryModel ServerModel { get; }

	public CargoOpenWorkbenchSlotInventoryEntityModel(int id, CargoOpenWorkbenchSlotEntityInventoryModel serverModel)
		: base(0)
	{
	}
}
