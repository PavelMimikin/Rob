using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class DamageData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CDamageTickIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, HitData> _003CHits_003Ek__BackingField;

		public IPrimitiveData<long> DamageTickIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageTickIndex_003Ek__BackingField;
			}
		}

		public DictionaryData<int, HitData> Hits
		{
			[CompilerGenerated]
			get
			{
				return _003CHits_003Ek__BackingField;
			}
		}
	}
}
