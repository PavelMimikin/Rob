using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Clan
{
	public class RegionUserClanRequestData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CExpirationTs_003Ek__BackingField;

		public IPrimitiveData<string> ClanId
		{
			[CompilerGenerated]
			get
			{
				return _003CClanId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ExpirationTs
		{
			[CompilerGenerated]
			get
			{
				return _003CExpirationTs_003Ek__BackingField;
			}
		}
	}
}
