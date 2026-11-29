using System;
using Models.References.Location;
using References.Attributes;

namespace Models.References.ClanBattle;

[BinarySerializable]
public class ClanBattleConfig
{
	public Func<ClanBattleTierDescription> SectorsClanBattleTierFunc { get; }

	public ClanBattleTierDescription SectorsClanBattleTier => null;

	public int CaptureFlagMaxProgress { get; }

	public int CaptureFlagTickProgressHeatAmount { get; }

	public int CaptureFlagTickProgressChillAmount { get; }

	public long ClanBattleJoinCooldown { get; }

	public Func<LocationDescription> SectorClanBattleLocationFunc { get; }

	public LocationDescription SectorClanBattleLocation => null;

	public ClanBattleConfig(Func<ClanBattleTierDescription> sectorsClanBattleTierFunc, int captureFlagMaxProgress, int captureFlagTickProgressHeatAmount, int captureFlagTickProgressChillAmount, long clanBattleJoinCooldown, Func<LocationDescription> sectorClanBattleLocationFunc)
	{
	}
}
