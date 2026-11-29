using Framework.Replication.Enum;
using Models.References;
using Models.References.Battle;
using Models.References.Location;

namespace Models.ReferencesProject.Descriptions;

public static class BattleSettingsDescriptions
{
	private static readonly Enum<BattleSettingsDescription> _enum;

	private const int _noRobberyMaxCopsCount = 0;

	public static ReadOnlyEnum<BattleSettingsDescription> Enum => null;

	public static BattleSettingsDescription Settlement { get; }

	public static BattleSettingsDescription SectorClanBattle { get; }

	public static BattleSettingsDescription TestSettlementShooter { get; }

	public static BattleSettingsDescription CityShooterSolo { get; }

	public static BattleSettingsDescription CityShooterParty { get; }

	public static BattleSettingsDescription CityClanBattle { get; }

	public static BattleSettingsDescription TestShooter { get; }

	public static BattleSettingsDescription Prison { get; }

	public static BattleSettingsDescription Hub { get; }

	public static BattleSettingsDescription SectorCenter { get; }

	private static BattleSettingsDescription New(string id, LocationCharacterSlotsDescription characterSlots, PlayerRoleDescription startRole, int maxCopsCount)
	{
		return null;
	}
}
