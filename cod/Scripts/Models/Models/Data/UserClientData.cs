using System.Runtime.CompilerServices;
using Framework.Replication.Data;

namespace Models.Data
{
	public class UserClientData : CompositeData
	{
		[CompilerGenerated]
		private readonly UserCommonPartData _003CCommonPart_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UserClientPartData _003CClientPart_003Ek__BackingField;

		public UserCommonPartData CommonPart
		{
			[CompilerGenerated]
			get
			{
				return _003CCommonPart_003Ek__BackingField;
			}
		}

		public UserClientPartData ClientPart
		{
			[CompilerGenerated]
			get
			{
				return _003CClientPart_003Ek__BackingField;
			}
		}

		public UserClientData()
		{
		}

		public UserClientData(UserCommonPartData commonPart, UserClientPartData clientPart)
		{
		}
	}
}
