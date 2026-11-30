using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data.Realm;
using Models.Models.Realm;

namespace Models.Data.RealmInfo.Realm
{
	public class LastCreatedRealmData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmNameData _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CStartTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<RealmVersion> _003CVersion_003Ek__BackingField;

		public IPrimitiveData<int> Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public RealmNameData Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> StartTs
		{
			[CompilerGenerated]
			get
			{
				return _003CStartTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<RealmVersion> Version
		{
			[CompilerGenerated]
			get
			{
				return _003CVersion_003Ek__BackingField;
			}
		}
	}
}
