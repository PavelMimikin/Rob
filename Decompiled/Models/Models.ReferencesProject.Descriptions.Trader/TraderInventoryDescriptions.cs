using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.Battle;
using Models.References.Inventory;
using Models.References.Realm;
using Models.References.Trader;

namespace Models.ReferencesProject.Descriptions.Trader;

public static class TraderInventoryDescriptions
{
	private static readonly Enum<TraderInventoryDescription> _enum;

	public static ReadOnlyEnum<TraderInventoryDescription> Enum => null;

	public static TraderInventoryDescription Laptop { get; }

	public static TraderInventoryDescription CityTrader { get; }

	public static TraderInventoryDescription CityTraderWeapon { get; }

	public static TraderInventoryDescription CityTraderArmor { get; }

	public static TraderInventoryDescription CityTraderElectronics { get; }

	public static TraderInventoryDescription CityTraderJewelry { get; }

	public static TraderInventoryDescription CityTraderAlcohol { get; }

	public static TraderInventoryDescription CityTraderComicsAlcohol { get; }

	public static TraderInventoryDescription CityTraderMedicine { get; }

	public static TraderInventoryDescription CityTraderCarParts { get; }

	private static TraderInventoryDescription New(string id, float buyPriceModifier, bool isVendorTreeLocked, IReadOnlyList<InventoryItemDescription> itemsWithoutTier, IReadOnlyDictionary<TierDescription, IReadOnlyList<InventoryItemDescription>> itemsListsByTiers, HashSet<PlayerRoleDescription> requiredPlayerRoles)
	{
		return null;
	}
}
