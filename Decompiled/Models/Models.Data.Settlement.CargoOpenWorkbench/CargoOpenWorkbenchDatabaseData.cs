using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.CargoOpenWorkbench;

namespace Models.Data.Settlement.CargoOpenWorkbench;

public class CargoOpenWorkbenchDatabaseData : CompositeData
{
	public IPrimitiveData<CargoOpenWorkbenchDescription> Description { get; }

	public ReferenceMapData<CargoOpenWorkbenchSlotDescription, CargoOpenWorkbenchSlotDatabaseData> Slots { get; }

	public CargoOpenWorkbenchUpgradesData UpgradesData { get; }
}
