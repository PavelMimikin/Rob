using System;
using Framework.Replication.Enum;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Models.ReferencesProject.Descriptions;

public static class ClanConquestObjectTypeDescriptions
{
	private static readonly Enum<ClanConquestObjectTypeDescription> _enum;

	public static ReadOnlyEnum<ClanConquestObjectTypeDescription> Enum => null;

	public static ClanConquestObjectTypeDescription CityCafePier { get; }

	public static ClanConquestObjectTypeDescription CityCafeEast { get; }

	public static ClanConquestObjectTypeDescription CityPharmacyShopWest { get; }

	public static ClanConquestObjectTypeDescription CityPharmacyShopEast { get; }

	public static ClanConquestObjectTypeDescription CityMiniMarketWest { get; }

	public static ClanConquestObjectTypeDescription CityMiniMarketEast { get; }

	public static ClanConquestObjectTypeDescription CityMiniMarketEastBridge { get; }

	public static ClanConquestObjectTypeDescription CityWeaponShopEast { get; }

	public static ClanConquestObjectTypeDescription CityWeaponShopWest { get; }

	public static ClanConquestObjectTypeDescription CityEquipShopEast { get; }

	public static ClanConquestObjectTypeDescription CityEquipShopWest { get; }

	public static ClanConquestObjectTypeDescription CityHotelSeasons { get; }

	public static ClanConquestObjectTypeDescription CityHotelReef { get; }

	public static ClanConquestObjectTypeDescription CityElectronicsStoreWest { get; }

	public static ClanConquestObjectTypeDescription CityElectronicsStoreEast { get; }

	public static ClanConquestObjectTypeDescription CityGasStation { get; }

	public static ClanConquestObjectTypeDescription CityStripClub { get; }

	public static ClanConquestObjectTypeDescription CityJewellryEast { get; }

	public static ClanConquestObjectTypeDescription CityJewellryWest { get; }

	public static ClanConquestObjectTypeDescription CityBank { get; }

	public static ClanConquestObjectTypeDescription CityGallery { get; }

	public static ClanConquestObjectTypeDescription CityGrandHotel { get; }

	private static ClanConquestObjectTypeDescription New(string id, float launderingDirtyCashPerPeriodBonus, int clanBattleBetMinAmount, int cashReward, Func<ClanBattleTierDescription> clanBattleTierFunc, RealmVersionedBoolValues isEnabled)
	{
		return null;
	}
}
