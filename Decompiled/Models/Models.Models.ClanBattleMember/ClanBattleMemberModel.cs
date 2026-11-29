using Models.Data;
using Models.Data.Clan;
using Models.References;
using Models.References.Clan;
using Models.References.ClanBattle;

namespace Models.Models.ClanBattleMember;

public class ClanBattleMemberModel
{
	private readonly ClanBattleMemberData _data;

	private readonly ClanBattleCharacterPositionData _positionData;

	public ClanBattleMemberSlotDescription ClanBattleMemberSlotDescription { get; }

	public bool IsEmpty => false;

	public bool IsAlive => false;

	public BattleCharacterSlotDescription BattleCharacterSlotDescription => null;

	public ClanBattleLeftReason LeftReason => null;

	public ClanRankDescription Rank => null;

	public string Nickname => null;

	public int X => 0;

	public int Z => 0;

	public ClanBattleMemberModel(ClanBattleMemberData data, ClanBattleMemberSlotDescription clanBattleMemberSlotDescription, ClanBattleCharacterPositionData positionData)
	{
	}

	public void Set(BattleCharacterSlotDescription slotDescription, ClanRankDescription rank, string nickname)
	{
	}

	public void UpdateClanRank(ClanRankDescription clanRank)
	{
	}

	public void Unset()
	{
	}

	public void SetPosition(int x, int z)
	{
	}

	public void SetLeft(ClanBattleLeftReason leftReason)
	{
	}
}
