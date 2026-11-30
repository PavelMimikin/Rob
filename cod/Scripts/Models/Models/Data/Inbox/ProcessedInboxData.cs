using Framework.Replication.Data.Set;
using Framework.Replication.PrimitiveSerializer;

namespace Models.Data.Inbox
{
	public class ProcessedInboxData : SetData<string>
	{
		public ProcessedInboxData()
			: base(0, (IPrimitiveSerializer<string>)null)
		{
		}
	}
}
