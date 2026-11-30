using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.BreakableCollider;

namespace Models.Data
{
	public class BreakableColliderSetData : CompositeData
	{
		[CompilerGenerated]
		private readonly BreakableColliderSetDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<LocationBreakableColliderDescription, IPrimitiveData<bool>> _003CBroken_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, BreakableColliderHitData> _003CHits_003Ek__BackingField;

		public BreakableColliderSetDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public ReferenceMapData<LocationBreakableColliderDescription, IPrimitiveData<bool>> Broken
		{
			[CompilerGenerated]
			get
			{
				return _003CBroken_003Ek__BackingField;
			}
		}

		public DictionaryData<int, BreakableColliderHitData> Hits
		{
			[CompilerGenerated]
			get
			{
				return _003CHits_003Ek__BackingField;
			}
		}

		public BreakableColliderSetData(BreakableColliderSetDescription description)
		{
		}
	}
}
