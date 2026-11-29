using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.CargoChargeWorkbench;

namespace Models.Data.Settlement.CargoChargeWorkbench;

public class CargoChargeWorkbenchData : CompositeData
{
	public IPrimitiveData<CargoChargeWorkbenchDescription> Description { get; }

	public CargoInventoryData CargoInventory { get; }

	public IPrimitiveData<long> LastUpdateTs { get; }

	public CargoChargeWorkbenchUpgradesData Upgrades { get; }
}
