using Models.Data.RealmInfo.ClanConquestSectors;
using Models.References.Clan;

namespace Game.Global.RealmInfo;

public readonly struct ClanConquestSectorModel(RealmClanConquestSectorData data)
{
	private readonly RealmClanConquestSectorData _data = null;

	public bool HasClan => false;

	public string ClanId => null;

	public string ClanTag => null;

	public string ClanName => null;

	public ClanEmblemDescription Emblem => null;

	public int ClanBattleStartOffsetIndex => 0;
}
