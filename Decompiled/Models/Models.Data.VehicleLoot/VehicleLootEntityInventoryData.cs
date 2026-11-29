using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.VehicleLoot;

public class VehicleLootEntityInventoryData : CompositeData
{
	public InventoryData Inventory { get; }

	public InventoryRevealIdData InventoryRevealId { get; }

	public CargoInventoryData CargoInventory { get; }

	public IPrimitiveData<string> OwnerNickname { get; }

	public IPrimitiveData<string> OwnerClanTag { get; }

	public PublicIdData PublicId { get; }

	public IPrimitiveData<int> DynamicLineCount { get; }
}
