using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.Barter;

namespace Models.ReferencesProject.Descriptions.Barter;

public static class BarterTraderDescriptions
{
	private static readonly Enum<BarterTraderDescription> _enum;

	public static ReadOnlyEnum<BarterTraderDescription> Enum => null;

	public static BarterTraderDescription Default { get; }

	public static BarterTraderDescription City { get; }

	private static BarterTraderDescription New(string id, IReadOnlyList<BarterRecipeDescription> recipes)
	{
		return null;
	}
}
