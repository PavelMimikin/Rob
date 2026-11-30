using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Models.Realm;

namespace Models.Data
{
	public class RealmImprisonmentYearsData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CRealmStartTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<RealmVersion> _003CRealmVersion_003Ek__BackingField;

		public IPrimitiveData<int> Years
		{
			[CompilerGenerated]
			get
			{
				return _003CYears_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> RealmStartTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmStartTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<RealmVersion> RealmVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmVersion_003Ek__BackingField;
			}
		}
	}
}
