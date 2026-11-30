using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.PrimitiveSerializer;

namespace Models.Data.Inbox
{
	public class UnprocessedInboxData : DictionaryData<string, InboxData>
	{
		public UnprocessedInboxData()
			: base(0, (IPrimitiveSerializer<string>)null, (Func<string, InboxData>)null)
		{
		}
	}
}
