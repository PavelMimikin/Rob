using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory;

public static class RestoreArmorDescriptions
{
	private static readonly Enum<RestoreArmorDescription> _enum;

	public static ReadOnlyEnum<RestoreArmorDescription> Enum => null;

	public static RestoreArmorDescription ArmorPlateUncommon { get; }

	public static RestoreArmorDescription ArmorPlateEpic { get; }

	private static RestoreArmorDescription New(string id, int segmentsCount)
	{
		return null;
	}
}
