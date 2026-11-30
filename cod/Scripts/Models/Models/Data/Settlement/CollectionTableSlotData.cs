using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Collection;

namespace Models.Data.Settlement
{
	public class CollectionTableSlotData : CompositeData
	{
		[CompilerGenerated]
		private readonly CollectionSlotData _003CCollectionSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CollectionItemSlotDescription, IPrimitiveData<int>> _003CItems_003Ek__BackingField;

		public CollectionSlotData CollectionSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionSlot_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CollectionItemSlotDescription, IPrimitiveData<int>> Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}
	}
}
