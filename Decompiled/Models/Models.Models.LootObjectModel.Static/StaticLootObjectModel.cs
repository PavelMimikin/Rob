using Framework.Replication.Data.Primitive;
using Models.References.LootObject;

namespace Models.Models.LootObjectModel.Static;

public class StaticLootObjectModel : LootObjectModel
{
	public StaticLootObjectDescription Description { get; }

	public override LootObjectItemDescription Item => null;

	public StaticLootObjectModel(IPrimitiveData<bool> isTaken, StaticLootObjectDescription description)
		: base(null)
	{
	}
}
