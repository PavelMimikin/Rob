using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.PrimitiveSerializer;

namespace Models.Data.Chat
{
	public class PrivateChatUsersData : DictionaryData<long, PrivateChatUserData>
	{
		public PrivateChatUsersData()
			: base(0, (IPrimitiveSerializer<long>)null, (Func<long, PrivateChatUserData>)null)
		{
		}
	}
}
