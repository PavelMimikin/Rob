using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.LootObject;

namespace Models.Models.LootObjectModel.Random
{
	public class RandomLootObjectModel : LootObjectModel
	{
		private readonly IPrimitiveData<LootObjectItemDescription> _item;

		[CompilerGenerated]
		private readonly RandomLootObjectDescription _003CDescription_003Ek__BackingField;

		public RandomLootObjectDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public override LootObjectItemDescription Item
		{
			get
			{
				return null;
			}
		}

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
}
