using Framework.Replication.Enum;
using Models.References;

namespace Models.ReferencesProject.Descriptions;

public static class BoltCutterDescriptions
{
	private static readonly Enum<BoltCutterDescription> _enum;

	public static ReadOnlyEnum<BoltCutterDescription> Enum => null;

	public static BoltCutterDescription Consumable { get; }

	public static BoltCutterDescription NotConsumable { get; }

	private static BoltCutterDescription New(string id, bool isConsumable)
	{
		return null;
	}
}
