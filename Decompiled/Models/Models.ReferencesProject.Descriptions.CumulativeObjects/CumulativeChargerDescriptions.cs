using Framework.Replication.Enum;
using Models.References.CumulativeObjects;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CumulativeObjects;

public static class CumulativeChargerDescriptions
{
	private static readonly Enum<CumulativeChargerDescription> _enum;

	public static ReadOnlyEnum<CumulativeChargerDescription> Enum => null;

	public static CumulativeChargerDescription CumulativeChargerUsbRubberDucky0 { get; }

	public static CumulativeChargerDescription CumulativeChargerUsbRubberDucky1 { get; }

	private static CumulativeChargerDescription New(string id, int cumulativePoints, CumulativeItemDescription targetCumulativeItem)
	{
		return null;
	}
}
