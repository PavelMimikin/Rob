using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Chat
{
	public class PrivateChatUserData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CName_003Ek__BackingField;

		public IPrimitiveData<long> Ts
		{
			[CompilerGenerated]
			get
			{
				return _003CTs_003Ek__BackingField;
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
	}
}
