using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Models.References.BuilderLoot;

namespace Models.Data.Settlement.Loot;

public class DatabaseBuilderLootData : CompositeData
{
	public BuilderLootDescription Description { get; }

	public IPrimitiveData<long> RemoveTs { get; }

	public DictionaryData<int, InventoryData> InventoryPages { get; }

	public DictionaryData<int, CargoInventoryData> CargoInventoryPages { get; }

	public IPrimitiveData<string> OwnerNickname { get; }

	public IPrimitiveData<string> OwnerClanTag { get; }

	public DatabaseBuilderLootData(BuilderLootDescription description)
	{
	}
}
