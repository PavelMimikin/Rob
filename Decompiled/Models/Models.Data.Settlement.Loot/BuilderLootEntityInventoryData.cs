using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Models.References.BuilderLoot;

namespace Models.Data.Settlement.Loot;

public class BuilderLootEntityInventoryData : CompositeData
{
	public BuilderLootDescription Description { get; }

	public DictionaryData<int, InventoryData> InventoryPages { get; }

	public DictionaryData<int, CargoInventoryData> CargoInventoryPages { get; }

	public IPrimitiveData<int> StartEntityId { get; }

	public IPrimitiveData<string> OwnerNickname { get; }

	public IPrimitiveData<string> OwnerClanTag { get; }

	public BuilderLootEntityInventoryData(BuilderLootDescription description)
	{
	}

	public BuilderLootEntityInventoryData(BuilderLootDescription description, DictionaryData<int, InventoryData> inventoryPages, DictionaryData<int, CargoInventoryData> cargoInventoryPages, IPrimitiveData<string> ownerNickname, IPrimitiveData<string> ownerClanTag)
	{
	}
}
