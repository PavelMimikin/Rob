using System.Collections.Generic;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;

namespace Models.Models.ClanConfirmations
{
	public class ClanConfirmationsModel
	{
		private readonly DictionaryData<int, IPrimitiveData<string>> _data;

		private readonly Dictionary<string, int> _privateIds;

		private int _index;

		public IEnumerable<string> PrivateIds
		{
			get
			{
				return null;
			}
		}

		public ClanConfirmationsModel(DictionaryData<int, IPrimitiveData<string>> data)
		{
		}

		public void UpdateAfterLoad()
		{
		}

		public bool Contains(string privateId)
		{
			return false;
		}

		public void Add(string privateId)
		{
		}

		public bool Remove(string privateId)
		{
			return false;
		}
	}
}
