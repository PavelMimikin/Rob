using Framework.Replication.Enum;
using Models.References.SettlementBuilding;

namespace Models.ReferencesProject.Descriptions.SettlementBuilding;

public static class SettlementBuildingDescriptions
{
	private static readonly Enum<SettlementBuildingDescription> _enum;

	public static ReadOnlyEnum<SettlementBuildingDescription> Enum => null;

	public static SettlementBuildingDescription BuildingCrypto_1 { get; }

	public static SettlementBuildingDescription BuildingLab_1 { get; }

	public static SettlementBuildingDescription BuildingFarm_1 { get; }

	public static SettlementBuildingDescription BuildingWeaponDiscount_1 { get; }

	public static SettlementBuildingDescription BuildingEquipmentDiscount_1 { get; }

	public static SettlementBuildingDescription BuildingDefensePoints { get; }

	public static SettlementBuildingDescription BuildingBlockStation { get; }

	public static SettlementBuildingDescription ImprovedAlcoholCargoExchange { get; }

	private static SettlementBuildingDescription New(string id)
	{
		return null;
	}
}
