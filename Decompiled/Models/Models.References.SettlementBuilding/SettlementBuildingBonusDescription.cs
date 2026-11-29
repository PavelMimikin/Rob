using System;
using System.Collections.Generic;
using Models.References.Cargo;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.Location;
using References.Attributes;

namespace Models.References.SettlementBuilding;

[BinarySerializable]
public class SettlementBuildingBonusDescription
{
	public float WeaponDiscount { get; }

	public bool HasWeaponDiscount => false;

	public float EquipmentDiscount { get; }

	public bool HasEquipmentDiscount => false;

	public float ChargedCargoCollectBonusRewardProbability { get; }

	public SettlementBuildingDefensePointsBonusDescription? DefensePoints { get; }

	public bool HasDefensePoints => false;

	public Func<LocationDescription> LocationFunc { get; }

	public LocationDescription LocationDescription => null;

	public bool HasSpecificLocation => false;

	public Lazy<HashSet<CargoDescription>> ImprovedCargoesToExchangeLazy { get; }

	public HashSet<CargoDescription> ImprovedCargoesToExchange => null;

	public bool HasImprovedCargoesToExchange => false;

	public Func<CargoChargeWorkbenchTypeDescription> CargoChargeCollectRewardBonusWorkbenchTypeFunc { get; }

	public CargoChargeWorkbenchTypeDescription CargoChargeCollectRewardBonusWorkbenchType => null;

	public bool HasCargoChargeCollectRewardBonus => false;

	public Lazy<Dictionary<CargoProductionWorkbenchDescription, float>> CargoProductionWorkbenchesSpeedModifierLazy { get; }

	public Dictionary<CargoProductionWorkbenchDescription, float> CargoProductionWorkbenchesSpeedModifier => null;

	public bool HasCargoProductionWorkbenchesSpeedModifier => false;

	public Lazy<Dictionary<CargoChargeWorkbenchTypeDescription, float>> CargoChargeWorkbenchesSpeedModifiersLazy { get; }

	public Dictionary<CargoChargeWorkbenchTypeDescription, float> CargoChargeWorkbenchesSpeedModifiers => null;

	public bool HasCargoChargeWorkbenchesSpeedModifiers => false;

	public Lazy<Dictionary<CargoWorkbenchTypeDescription, float>> CargoOpenWorkbenchesSpeedModifiersLazy { get; }

	public Dictionary<CargoWorkbenchTypeDescription, float> CargoOpenWorkbenchesSpeedModifiers => null;

	public bool HasCargoOpenWorkbenchesSpeedModifiers => false;

	public SettlementBuildingBonusDescription(float weaponDiscount, float equipmentDiscount, float chargedCargoCollectBonusRewardProbability, SettlementBuildingDefensePointsBonusDescription? defensePoints, Func<LocationDescription> locationFunc, Lazy<HashSet<CargoDescription>> improvedCargoesToExchangeLazy, Func<CargoChargeWorkbenchTypeDescription> cargoChargeCollectRewardBonusWorkbenchTypeFunc, Lazy<Dictionary<CargoProductionWorkbenchDescription, float>> cargoProductionWorkbenchesSpeedModifierLazy, Lazy<Dictionary<CargoChargeWorkbenchTypeDescription, float>> cargoChargeWorkbenchesSpeedModifiersLazy, Lazy<Dictionary<CargoWorkbenchTypeDescription, float>> cargoOpenWorkbenchesSpeedModifiersLazy)
	{
	}

	private static SettlementBuildingBonusDescription New(float weaponDiscount, float equipmentDiscount, float chargedCargoCollectBonusRewardProbability, SettlementBuildingDefensePointsBonusDescription? defensePoints, Func<LocationDescription> locationFunc, HashSet<CargoDescription> improvedCargoesToExchange, CargoChargeWorkbenchTypeDescription cargoChargeCollectRewardBonusWorkbenchType, Dictionary<CargoProductionWorkbenchDescription, float> cargoProductionWorkbenchesSpeedModifier, Dictionary<CargoChargeWorkbenchTypeDescription, float> cargoChargeWorkbenchesSpeedModifiers, Dictionary<CargoWorkbenchTypeDescription, float> cargoOpenWorkbenchesSpeedModifiers)
	{
		return null;
	}

	public static SettlementBuildingBonusDescription CreateEmptyBonus()
	{
		return null;
	}

	public static SettlementBuildingBonusDescription CreateWeaponDiscount(float weaponDiscount)
	{
		return null;
	}

	public static SettlementBuildingBonusDescription CreateEquipmentDiscount(float equipmentDiscount)
	{
		return null;
	}

	public static SettlementBuildingBonusDescription CreateDefensePoints(int mainBuildingPoints, int outbuildingPoints, int compoundWallPoints, int settlementLocationEntityPoints)
	{
		return null;
	}

	public static SettlementBuildingBonusDescription CreateSpecificLocation(Func<LocationDescription> locationFunc)
	{
		return null;
	}

	public static SettlementBuildingBonusDescription CreateImprovedCargoExchange(HashSet<CargoDescription> improvedCargoesToExchange)
	{
		return null;
	}

	public static SettlementBuildingBonusDescription CreateChargedCargoesWithCollectRewardBonuses(CargoChargeWorkbenchTypeDescription cargoChargeCollectRewardBonusWorkbenchType, float chargedCargoCollectBonusRewardProbability)
	{
		return null;
	}

	public static SettlementBuildingBonusDescription CreateWorkbenchesSpeedModifierBonuses(Dictionary<CargoProductionWorkbenchDescription, float> cargoProductionWorkbenchesSpeedModifier, Dictionary<CargoChargeWorkbenchTypeDescription, float> cargoChargeWorkbenchesSpeedModifier, Dictionary<CargoWorkbenchTypeDescription, float> cargoOpenWorkbenchesSpeedModifier)
	{
		return null;
	}
}
