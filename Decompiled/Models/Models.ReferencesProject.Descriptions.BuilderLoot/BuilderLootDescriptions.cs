using Framework.Replication.Enum;
using Models.References.BuilderLoot;
using Models.References.Interact;

namespace Models.ReferencesProject.Descriptions.BuilderLoot;

public static class BuilderLootDescriptions
{
	private static readonly Enum<BuilderLootDescription> _enum;

	public static ReadOnlyEnum<BuilderLootDescription> Enum => null;

	public static BuilderLootDescription BuildingLoot { get; }

	public static BuilderLootDescription PlotLoot { get; }

	private static BuilderLootDescription New(string id, int maxInventoryPagesCount, int maxCargoInventoryPagesCount, float height, InteractDescription interactDescription)
	{
		return null;
	}
}
