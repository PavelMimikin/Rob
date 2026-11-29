using System;
using Framework.Replication.Enum;
using Models.References.Inventory;
using Models.References.RobberAuthority;

namespace Models.ReferencesProject.Descriptions.Inventory;

public static class CumulativeItemDescriptions
{
	private static readonly Enum<CumulativeItemDescription> _enum;

	public static ReadOnlyEnum<CumulativeItemDescription> Enum => null;

	public static CumulativeItemDescription DepositBoxKey { get; }

	public static CumulativeItemDescription UsbRubberDucky { get; }

	public static CumulativeItemDescription Tablet { get; }

	public static CumulativeItemDescription CargoManifest1 { get; }

	public static CumulativeItemDescription CargoManifest2 { get; }

	public static CumulativeItemDescription CargoManifest3 { get; }

	public static CumulativeItemDescription ActionCamera1 { get; }

	public static CumulativeItemDescription ActionCamera2 { get; }

	public static CumulativeItemDescription ActionCamera3 { get; }

	private static CumulativeItemDescription New(string id, CumulativeItemTypeDescription cumulativeItemType, int maxPointsAmount, Func<InventoryItemDescription> itemForConversion, RobberAuthorityLevelDescription requiredAuthorityLevel)
	{
		return null;
	}
}
