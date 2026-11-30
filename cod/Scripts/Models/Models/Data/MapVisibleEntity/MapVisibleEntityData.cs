using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Models.LocationBounds;

namespace Models.Data.MapVisibleEntity
{
	public class MapVisibleEntityData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CEntityId_003Ek__BackingField;

		public IPrimitiveData<int> X
		{
			[CompilerGenerated]
			get
			{
				return _003CX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Z
		{
			[CompilerGenerated]
			get
			{
				return _003CZ_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public MapVisibleEntityData(LocationBoundsModel locationBoundsModel)
		{
		}
	}
}
