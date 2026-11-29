using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Cargo;
using Models.References.CargoProductionWorkbench;

namespace Models.Data.Settlement.CargoProductionWorkbench;

public class CargoProductionWorkbenchData : CompositeData
{
	public IPrimitiveData<CargoProductionWorkbenchDescription> Description { get; }

	public IPrimitiveData<CargoProductionWorkbenchRecipeDescription> Recipe { get; }

	public IPrimitiveData<long> EndTs { get; }

	public IPrimitiveData<int> ResultCountLeft { get; }

	public CargoProductionWorkbenchUpgradesData Upgrades { get; }

	public ReferenceMapData<CargoProductionWorkbenchResultCargoSlotDescription, IPrimitiveData<CargoDescription>> ResultCargoSlots { get; }
}
