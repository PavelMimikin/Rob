using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Mail;

public class MailboxData : CompositeData
{
	public IPrimitiveData<int> Index { get; }

	public DictionaryData<int, MailData> Mails { get; }

	public void Clear()
	{
	}
}
