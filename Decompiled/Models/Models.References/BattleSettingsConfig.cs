using System;
using System.Collections.Generic;
using Models.References.BattlePartyMode;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class BattleSettingsConfig
{
	public Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> ShooterCity { get; }

	public Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> SectorCenter { get; }

	public Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> ShooterTest { get; }

	public Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> ShooterBlocking { get; }

	public Func<BattleSettingsDescription> SettlementSettlement { get; }

	public Func<BattleSettingsDescription> SettlementSettlement2 { get; }

	public Func<BattleSettingsDescription> SectorClanBattle { get; }

	public Func<BattleSettingsDescription> ClanBattleCity { get; }

	public Func<BattleSettingsDescription> PrisonPrison { get; }

	public Func<BattleSettingsDescription> HubHub { get; }

	public BattleSettingsConfig(Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> shooterCity, Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> sectorCenter, Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> shooterTest, Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> shooterBlocking, Func<BattleSettingsDescription> settlementSettlement, Func<BattleSettingsDescription> settlementSettlement2, Func<BattleSettingsDescription> sectorClanBattle, Func<BattleSettingsDescription> clanBattleCity, Func<BattleSettingsDescription> prisonPrison, Func<BattleSettingsDescription> hubHub)
	{
	}
}
