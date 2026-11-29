using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.LootObject;

namespace Models.Models.LootObjectModel.Random;

public class RandomLootObjectModel : LootObjectModel
{
	private readonly IPrimitiveData<LootObjectItemDescription> _item;

	public RandomLootObjectDescription Description { get; }

	public bool IsEmpty => false;

	public override LootObjectItemDescription Item => null;

	public RandomLootObjectModel(RandomLootObjectData data, RandomLootObjectDescription description)
		: base(null)
	{
	}

	public override void Reset()
	{
	}

	public void SetItem(LootObjectItemDescription item)
	{
	}
}
