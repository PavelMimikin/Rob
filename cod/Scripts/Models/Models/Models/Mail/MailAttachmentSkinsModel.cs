using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Data.Set;

namespace Models.Models.Mail
{
	public class MailAttachmentSkinsModel<T> : IEnumerable<T>, IEnumerable
	{
		private readonly SetData<T> _data;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public MailAttachmentSkinsModel(SetData<T> data)
		{
		}

		public void Set(HashSet<T> skins)
		{
		}

		public HashSet<T>.Enumerator GetEnumerator()
		{
			return default(HashSet<T>.Enumerator);
		}

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
