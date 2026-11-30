using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data.Options;
using Models.Utils.Data.Option;

namespace Models.Data.Clan
{
	public class ClanRequestData : OptionCompositeData<RoomDataOption>
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CExpirationTs_003Ek__BackingField;

		public IPrimitiveData<long> PublicId
		{
			[CompilerGenerated]
			get
			{
				return _003CPublicId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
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
