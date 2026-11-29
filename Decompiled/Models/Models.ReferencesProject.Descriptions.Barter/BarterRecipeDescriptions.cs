using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.Barter;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Barter;

public static class BarterRecipeDescriptions
{
	private static readonly Enum<BarterRecipeDescription> _enum;

	public static ReadOnlyEnum<BarterRecipeDescription> Enum => null;

	public static BarterRecipeDescription Drill1 { get; }

	public static BarterRecipeDescription GlassCutter1 { get; }

	public static BarterRecipeDescription VipKey1 { get; }

	public static BarterRecipeDescription VipKey2 { get; }

	public static BarterRecipeDescription Decoder1 { get; }

	public static BarterRecipeDescription Decoder2 { get; }

	public static BarterRecipeDescription PoliceBadge1 { get; }

	public static BarterRecipeDescription DefenseModule2 { get; }

	public static BarterRecipeDescription EvictPlot1 { get; }

	private static BarterRecipeDescription New(string id, IReadOnlyDictionary<InventoryItemDescription, int> recipeIn, InventoryItemDescription recipeOut)
	{
		return null;
	}
}
