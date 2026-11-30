using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.PrimitiveSerializer;

namespace Models.Data.Chat
{
	public class PrivateChatMessagesData : DictionaryData<int, PrivateChatMessageData>
	{
		public PrivateChatMessagesData(int capacity)
			: base(0, (IPrimitiveSerializer<int>)null, (Func<int, PrivateChatMessageData>)null)
		{
		}
	}
}
