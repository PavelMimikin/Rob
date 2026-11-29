using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions;

public static class CumulativeItemTypeDescriptions
{
	private static readonly Enum<CumulativeItemTypeDescription> _enum;

	public static ReadOnlyEnum<CumulativeItemTypeDescription> Enum => null;

	public static CumulativeItemTypeDescription DepositBoxKey { get; }

	public static CumulativeItemTypeDescription UsbRubber { get; }

	public static CumulativeItemTypeDescription Tablet { get; }

	public static CumulativeItemTypeDescription CargoManifest { get; }

	public static CumulativeItemTypeDescription ActionCamera { get; }

	public static CumulativeItemTypeDescription LabFlask { get; }

	private static CumulativeItemTypeDescription New(string id, bool requiresAuthority)
	{
		return null;
	}
}
