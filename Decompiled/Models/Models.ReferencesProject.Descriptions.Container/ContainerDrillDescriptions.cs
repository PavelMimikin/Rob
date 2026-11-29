using Framework.Replication.Enum;
using Models.References.Container;

namespace Models.ReferencesProject.Descriptions.Container;

public static class ContainerDrillDescriptions
{
	private static readonly Enum<ContainerDrillDescription> _enum;

	public static ReadOnlyEnum<ContainerDrillDescription> Enum => null;

	public static ContainerDrillDescription None { get; }

	public static ContainerDrillDescription Easy { get; }

	public static ContainerDrillDescription Medium { get; }

	public static ContainerDrillDescription Hard { get; }

	private static ContainerDrillDescription New(string id, bool canBeDrilled, long drillTime)
	{
		return null;
	}
}
