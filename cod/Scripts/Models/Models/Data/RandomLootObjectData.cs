using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.LootObject;

namespace Models.Data
{
	public class RandomLootObjectData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<LootObjectItemDescription> _003CItem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsTaken_003Ek__BackingField;

		public IPrimitiveData<LootObjectItemDescription> Item
		{
			[CompilerGenerated]
			get
			{
				return _003CItem_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsTaken
		{
			[CompilerGenerated]
			get
			{
				return _003CIsTaken_003Ek__BackingField;
			}
		}
	}
}
