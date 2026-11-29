using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.LootObject;

namespace Models.Data;

public class RandomLootObjectData : CompositeData
{
	public IPrimitiveData<LootObjectItemDescription> Item { get; }

	public IPrimitiveData<bool> IsTaken { get; }
}
