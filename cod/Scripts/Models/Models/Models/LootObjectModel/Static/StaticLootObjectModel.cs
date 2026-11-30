using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.References.LootObject;

namespace Models.Models.LootObjectModel.Static
{
	public class StaticLootObjectModel : LootObjectModel
	{
		[CompilerGenerated]
		private readonly StaticLootObjectDescription _003CDescription_003Ek__BackingField;

		public StaticLootObjectDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public override LootObjectItemDescription Item
		{
			get
			{
				return null;
			}
		}

		public StaticLootObjectModel(IPrimitiveData<bool> isTaken, StaticLootObjectDescription description)
			: base(null)
		{
		}
	}
}
