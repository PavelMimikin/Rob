using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Chat
{
	public class PrivateChatMessageData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CMessage_003Ek__BackingField;

		public IPrimitiveData<long> Ts
		{
			[CompilerGenerated]
			get
			{
				return _003CTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> PublicId
		{
			[CompilerGenerated]
			get
			{
				return _003CPublicId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Message
		{
			[CompilerGenerated]
			get
			{
				return _003CMessage_003Ek__BackingField;
			}
		}
	}
}
