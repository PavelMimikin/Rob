using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Models.Data.Mail;
using Models.References.Mail;

namespace Models.Models.Mail
{
	public class MailboxModel : IEnumerable<MailModel>, IEnumerable
	{
		private readonly IPrimitiveData<int> _indexData;

		private readonly IDictionaryData<int, MailData> _mailsData;

		private readonly IPrimitiveData<long> _lastChangeTs;

		private readonly Dictionary<int, MailModel> _mailsByKey;

		private readonly List<int> _toRemove;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public long LastChangeTs
		{
			get
			{
				return 0L;
			}
		}

		public MailboxModel(MailboxData data, IPrimitiveData<long> lastChangeTs)
		{
		}

		public void UpdateModelsAfterDataUpdate()
		{
		}

		public bool TryGet(int id, out MailModel mailModel)
		{
			mailModel = null;
			return false;
		}

		public void Add(MailDescription description, long now, MailAttachments attachments)
		{
		}

		public void Remove(int key, long now)
		{
		}

		public void Clear(long now)
		{
		}

		public Dictionary<int, MailModel>.ValueCollection.Enumerator GetEnumerator()
		{
			return default(Dictionary<int, MailModel>.ValueCollection.Enumerator);
		}

		IEnumerator<MailModel> IEnumerable<MailModel>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
