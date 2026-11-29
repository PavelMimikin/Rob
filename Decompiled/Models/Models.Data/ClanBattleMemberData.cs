using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Clan;
using Models.References.ClanBattle;

namespace Models.Data;

public class ClanBattleMemberData : CompositeData
{
	public IPrimitiveData<ClanBattleLeftReason> LeftReason { get; }

	public IPrimitiveData<ClanRankDescription> Rank { get; }

	public IPrimitiveData<BattleCharacterSlotDescription> BattleCharacterSlot { get; }

	public IPrimitiveData<string> Nickname { get; }
}
