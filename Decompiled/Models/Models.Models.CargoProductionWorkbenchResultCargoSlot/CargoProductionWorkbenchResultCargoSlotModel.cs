using Framework.Replication.Data.Primitive;
using Models.Models.PrimitiveModel;
using Models.References.Cargo;
using Models.References.CargoProductionWorkbench;

namespace Models.Models.CargoProductionWorkbenchResultCargoSlot;

public class CargoProductionWorkbenchResultCargoSlotModel
{
	public CargoProductionWorkbenchResultCargoSlotDescription Slot { get; }

	public IPrimitiveModel<CargoDescription> Cargo { get; }

	public CargoProductionWorkbenchResultCargoSlotModel(CargoProductionWorkbenchResultCargoSlotDescription slot, IPrimitiveData<CargoDescription> data)
	{
	}
}
