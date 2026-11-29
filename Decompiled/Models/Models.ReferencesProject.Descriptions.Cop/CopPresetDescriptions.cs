using Framework.Replication.Enum;
using Models.References.Car;
using Models.References.Cop;

namespace Models.ReferencesProject.Descriptions.Cop;

public static class CopPresetDescriptions
{
	private static readonly Enum<CopPresetDescription> _enum;

	public static ReadOnlyEnum<CopPresetDescription> Enum => null;

	public static CopPresetDescription Default1 { get; }

	public static CopPresetDescription Default2 { get; }

	public static CopPresetDescription Default3 { get; }

	public static CopPresetDescription Preset0 { get; }

	public static CopPresetDescription Preset1 { get; }

	public static CopPresetDescription Preset3 { get; }

	public static CopPresetDescription Preset4 { get; }

	private static CopPresetDescription New(string id, PoliceBadgeDescription priceBadge, int priceAmount, CopCustomizeDescription customize, CopEquipDescription equip, CarDescription car)
	{
		return null;
	}
}
