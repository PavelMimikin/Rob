using System;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory;

public static class AmmoDescriptions
{
	private static readonly Enum<AmmoDescription> _enum;

	public static ReadOnlyEnum<AmmoDescription> Enum => null;

	public static AmmoDescription Rifle { get; }

	public static AmmoDescription MP { get; }

	public static AmmoDescription Shotgun { get; }

	public static AmmoDescription Pistol { get; }

	private static AmmoDescription New(string id, int basePrice, Func<InventoryItemSellPriceModifier> sellPriceModifierFunc)
	{
		return null;
	}
}
