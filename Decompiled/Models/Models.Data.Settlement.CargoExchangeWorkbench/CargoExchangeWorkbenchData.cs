using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.CargoExchangeWorkbench;

namespace Models.Data.Settlement.CargoExchangeWorkbench;

public class CargoExchangeWorkbenchData : CompositeData
{
	public IPrimitiveData<CargoExchangeWorkbenchDescription> Description { get; }

	public ReferenceMapData<CargoExchangeWorkbenchSlotDescription, CargoExchangeWorkbenchSlotData> Slots { get; }

	public ReferenceMapData<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData<CargoExchangeWorkbenchSpeedupUpgradeDescription>> SpeedupUpgradeSlots { get; }

	public ReferenceMapData<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveData<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription>> AdditionalSlotUpgradeSlots { get; }

	public CargoExchangeWorkbenchData()
	{
	}

	public CargoExchangeWorkbenchData(CargoExchangeWorkbenchData data)
	{
	}
}
