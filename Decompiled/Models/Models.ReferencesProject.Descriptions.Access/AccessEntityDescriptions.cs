using Framework.Replication.Enum;
using Models.References.Access;
using Models.References.GrandHeist;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Access;

public static class AccessEntityDescriptions
{
	private static readonly Enum<AccessEntityDescription> _enum;

	public static ReadOnlyEnum<AccessEntityDescription> Enum => null;

	public static AccessEntityDescription Test { get; }

	public static AccessEntityDescription Buletti { get; }

	public static AccessEntityDescription FabergeEgg { get; }

	private static AccessEntityDescription New(string id, long castTime, long accessGettingDuration, long accessResetDuration, int accessResetCopSalaryReward, InventoryItemDescription accessItem, GrandHeistDescription grandHeistDescription)
	{
		return null;
	}
}
