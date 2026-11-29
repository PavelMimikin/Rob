using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class BattleCharacterSlotData : CompositeData
{
	public IPrimitiveData<int> EntityId { get; }

	public IPrimitiveData<long> PublicId { get; }

	public IPrimitiveData<string> Nickname { get; }

	public IPrimitiveData<string> ClanTag { get; }

	public IPrimitiveData<string> EOSProductUserId { get; }

	public IPrimitiveData<bool> HasChatAccess { get; }
}
