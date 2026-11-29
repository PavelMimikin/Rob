using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory;

public static class ArmorDescriptions
{
	private static readonly Enum<ArmorDescription> _enum;

	public static ReadOnlyEnum<ArmorDescription> Enum => null;

	public static ArmorDescription Armor1Mk1 { get; }

	public static ArmorDescription Armor1Mk2 { get; }

	public static ArmorDescription Armor2Mk1 { get; }

	public static ArmorDescription Armor2Mk2 { get; }

	public static ArmorDescription Armor2Mk3 { get; }

	public static ArmorDescription Armor3Mk1 { get; }

	public static ArmorDescription Armor3Mk2 { get; }

	public static ArmorDescription Armor3Mk3 { get; }

	public static ArmorDescription Armor4Mk1 { get; }

	public static ArmorDescription Armor4Mk2 { get; }

	public static ArmorDescription Armor4Mk3 { get; }

	public static ArmorDescription Armor5Mk1 { get; }

	private static ArmorDescription New(string id, int segmentsCount, float blockingRate)
	{
		return null;
	}
}
