using System.Collections.Generic;
using Models.References;
using Models.References.BattlePartyMode;

namespace Models.ReferencesProject.Descriptions;

public static class BattleSettingsConfigs
{
	public static BattleSettingsConfig Default { get; }

	private static BattleSettingsConfig New(IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription> shooterCity, IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription> sectorCenter, IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription> shooterTest, IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription> shooterBlocking, BattleSettingsDescription settlementSettlement, BattleSettingsDescription settlementSettlement2, BattleSettingsDescription sectorClanBattle, BattleSettingsDescription clanBattleCity, BattleSettingsDescription prisonPrison, BattleSettingsDescription hubHub)
	{
		return null;
	}

	private static IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription> New(IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription> battleSettings)
	{
		return null;
	}

	private static bool ValidatePartyFilters(IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription> battleSettings)
	{
		return false;
	}
}
