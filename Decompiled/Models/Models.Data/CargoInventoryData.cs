using System;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.References.CargoInventory;

namespace Models.Data;

public class CargoInventoryData : ReferenceMapData<CargoInventorySlotDescription, CargoData>
{
	public CargoInventoryDescription Description { get; }

	public CargoInventoryData(CargoInventoryDescription description)
		: base((IEnum<CargoInventorySlotDescription>)null, (Func<CargoInventorySlotDescription, CargoData>)null)
	{
	}
}
