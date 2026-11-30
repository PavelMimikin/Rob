using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Models.References.LootObject;

namespace Models.Data
{
	public class LootObjectItemData : ReferenceData<LootObjectItemDescription>
	{
		public LootObjectItemData()
			: base((IEnum<LootObjectItemDescription>)null)
		{
		}
	}
}
