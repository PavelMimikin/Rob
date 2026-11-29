using System.Collections.Generic;
using Models.Data.Chat;

namespace Game.Global.Chat.BlackList;

public class BlackListModel
{
	private readonly BlacklistData _data;

	public bool IsMaxCount => false;

	public string this[long publicId] => null;

	public Dictionary<long, Framework.Replication.Data.Primitive.IPrimitiveData<string>>.KeyCollection PublicIds => null;

	public BlackListModel(BlacklistData data)
	{
	}

	public bool Contains(long publicId)
	{
		return false;
	}
}
