using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.PrimitiveSerializer;

namespace Models.Data.Chat
{
	public class ChatMessagesData : DictionaryData<int, ChatMessageData>
	{
		public ChatMessagesData(int capacity)
			: base(0, (IPrimitiveSerializer<int>)null, (Func<int, ChatMessageData>)null)
		{
		}
	}
}
