using System;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class BattleModeConfig
{
	public Func<BattleModeDescription> SettlementFunc { get; }

	public BattleModeDescription Settlement => null;

	public Func<BattleModeDescription> ShooterFunc { get; }

	public BattleModeDescription Shooter => null;

	public Func<BattleModeDescription> ClanBattleFunc { get; }

	public BattleModeDescription ClanBattle => null;

	public Func<BattleModeDescription> PrisonFunc { get; }

	public BattleModeDescription Prison => null;

	public Func<BattleModeDescription> HubFunc { get; }

	public BattleModeDescription Hub => null;

	public Func<BattleModeDescription> SectorCenterFunc { get; }

	public BattleModeDescription SectorCenter => null;

	public BattleModeConfig(Func<BattleModeDescription> settlementFunc, Func<BattleModeDescription> shooterFunc, Func<BattleModeDescription> clanBattleFunc, Func<BattleModeDescription> prisonFunc, Func<BattleModeDescription> hubFunc, Func<BattleModeDescription> sectorCenterFunc)
	{
	}
}
