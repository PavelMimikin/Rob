using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;
using Models.References.Collection;

namespace Models.Data.Settlement
{
	public class CollectionSlotData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<CollectionDescription> _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ListData<IPrimitiveData<CollectionDescription>> _003CLastSelectedCollections_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CRefreshCooldownEndTs_003Ek__BackingField;

		public IPrimitiveData<CollectionDescription> Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public ListData<IPrimitiveData<CollectionDescription>> LastSelectedCollections
		{
			[CompilerGenerated]
			get
			{
				return _003CLastSelectedCollections_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> RefreshCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRefreshCooldownEndTs_003Ek__BackingField;
			}
		}
	}
}
