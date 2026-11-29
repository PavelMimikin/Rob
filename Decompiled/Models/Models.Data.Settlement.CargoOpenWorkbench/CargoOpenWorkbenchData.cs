using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.CargoOpenWorkbench;

namespace Models.Data.Settlement.CargoOpenWorkbench;

public class CargoOpenWorkbenchData : CompositeData
{
	public IPrimitiveData<CargoOpenWorkbenchDescription> Description { get; }

	public ReferenceMapData<CargoOpenWorkbenchSlotDescription, CargoOpenWorkbenchSlotPublicData> Slots { get; }

	public CargoOpenWorkbenchUpgradesData UpgradesData { get; }

	public CargoOpenWorkbenchData()
	{
	}

	public CargoOpenWorkbenchData(CargoOpenWorkbenchDatabaseData cargoOpenWorkbenchDatabaseData)
	{
	}
}
