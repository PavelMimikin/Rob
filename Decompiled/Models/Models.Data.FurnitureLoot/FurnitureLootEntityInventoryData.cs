using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;

namespace Models.Data.FurnitureLoot;

public class FurnitureLootEntityInventoryData : CompositeData
{
	public IPrimitiveData<string> Name { get; }

	public IPrimitiveData<string> ClanTag { get; }

	public DictionaryData<int, InventoryData> InventoryPages { get; }

	public DictionaryData<int, CargoInventoryData> CargoInventoryPages { get; }
}
