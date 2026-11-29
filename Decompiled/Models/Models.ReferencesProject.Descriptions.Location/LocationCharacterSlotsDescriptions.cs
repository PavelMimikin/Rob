using Framework.Replication.Enum;
using Models.References.Location;

namespace Models.ReferencesProject.Descriptions.Location;

public static class LocationCharacterSlotsDescriptions
{
	private static readonly Enum<LocationCharacterSlotsDescription> _enum;

	public static ReadOnlyEnum<LocationCharacterSlotsDescription> Enum => null;

	public static LocationCharacterSlotsDescription Hub { get; }

	public static LocationCharacterSlotsDescription Settlement { get; }

	public static LocationCharacterSlotsDescription ShooterSolo { get; }

	public static LocationCharacterSlotsDescription ShooterParty { get; }

	public static LocationCharacterSlotsDescription ClanBattle { get; }

	public static LocationCharacterSlotsDescription Prison { get; }

	public static LocationCharacterSlotsDescription SectorCenter { get; }

	private static LocationCharacterSlotsDescription New(string id, int slotsCount)
	{
		return null;
	}
}
