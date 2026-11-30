using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Mail
{
	public class MailboxData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, MailData> _003CMails_003Ek__BackingField;

		public IPrimitiveData<int> Index
		{
			[CompilerGenerated]
			get
			{
				return _003CIndex_003Ek__BackingField;
			}
		}

		public DictionaryData<int, MailData> Mails
		{
			[CompilerGenerated]
			get
			{
				return _003CMails_003Ek__BackingField;
			}
		}

		public void Clear()
		{
		}
	}
}
