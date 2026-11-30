using System.Collections.Generic;
using Models.Data.Chat;

namespace Game.Global.Chat.BlackList
{
	public class BlackListModel
	{
		private readonly BlacklistData _data;

		public bool IsMaxCount
		{
			get
			{
				return false;
			}
		}

		public string this[long publicId]
		{
			get
			{
				return null;
			}
		}

		public Dictionary<long, Framework.Replication.Data.Primitive.IPrimitiveData<string>>.KeyCollection PublicIds
		{
			get
			{
				return null;
			}
		}

		public BlackListModel(BlacklistData data)
		{
		}

		public bool Contains(long publicId)
		{
			return false;
		}
	}
}
