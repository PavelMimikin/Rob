using System;
using Framework.Replication.Enum;
using Models.References.Inventory;
using Models.References.Roulette;

namespace Models.ReferencesProject.Descriptions.Roulette;

public static class RouletteChipDescriptions
{
	private static readonly Enum<RouletteChipDescription> _enum;

	public static ReadOnlyEnum<RouletteChipDescription> Enum => null;

	public static RouletteChipDescription Chip1k { get; }

	public static RouletteChipDescription Chip5k { get; }

	public static RouletteChipDescription Chip25k { get; }

	public static RouletteChipDescription Chip50k { get; }

	public static RouletteChipDescription Chip100k { get; }

	private static RouletteChipDescription New(string id, int denomination, Func<InventoryItemDescription> itemFunc)
	{
		return null;
	}
}
