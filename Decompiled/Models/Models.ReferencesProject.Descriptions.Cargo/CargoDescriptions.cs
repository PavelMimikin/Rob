using System;
using Framework.Replication.Enum;
using Models.References.Cargo;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Cargo;

public static class CargoDescriptions
{
	private static Enum<CargoDescription> _enum;

	public static ReadOnlyEnum<CargoDescription> Enum => null;

	public static CargoDescription BankCashBag { get; }

	public static CargoDescription BushGrowing1 { get; }

	public static CargoDescription BushGrowing2 { get; }

	public static CargoDescription BushGrowing3 { get; }

	public static CargoDescription BushMature1 { get; }

	public static CargoDescription BushMature2 { get; }

	public static CargoDescription BushMature3 { get; }

	public static CargoDescription CargoAlcoholGrade1 { get; }

	public static CargoDescription CargoAlcoholGrade2 { get; }

	public static CargoDescription CargoAlcoholGrade3 { get; }

	public static CargoDescription CargoAmmo { get; }

	public static CargoDescription CargoAmmoCommon { get; }

	public static CargoDescription CargoCarparts { get; }

	public static CargoDescription CargoCarpartsCommon { get; }

	public static CargoDescription CargoElectronics { get; }

	public static CargoDescription CargoElectronicsCommon { get; }

	public static CargoDescription CargoEquip { get; }

	public static CargoDescription CargoEquipCommon { get; }

	public static CargoDescription CargoJewelry { get; }

	public static CargoDescription CargoJewelryCommon { get; }

	public static CargoDescription CargoMedicine { get; }

	public static CargoDescription CargoMedicineCommon { get; }

	public static CargoDescription CargoMinimarket { get; }

	public static CargoDescription CargoMinimarketCommon { get; }

	public static CargoDescription CargoSafe { get; }

	public static CargoDescription CargoSafeLegendary { get; }

	public static CargoDescription CargoStatue1 { get; }

	public static CargoDescription CargoStatue2 { get; }

	public static CargoDescription CargoStatue3 { get; }

	public static CargoDescription CargoStatue4 { get; }

	public static CargoDescription CashBag { get; }

	public static CargoDescription CollectionRewardCargo0 { get; }

	public static CargoDescription CollectionRewardCargo1 { get; }

	public static CargoDescription CollectionRewardCargo10 { get; }

	public static CargoDescription CollectionRewardCargo11 { get; }

	public static CargoDescription CollectionRewardCargo12 { get; }

	public static CargoDescription CollectionRewardCargo13 { get; }

	public static CargoDescription CollectionRewardCargo14 { get; }

	public static CargoDescription CollectionRewardCargo15 { get; }

	public static CargoDescription CollectionRewardCargo16 { get; }

	public static CargoDescription CollectionRewardCargo17 { get; }

	public static CargoDescription CollectionRewardCargo18 { get; }

	public static CargoDescription CollectionRewardCargo19 { get; }

	public static CargoDescription CollectionRewardCargo2 { get; }

	public static CargoDescription CollectionRewardCargo20 { get; }

	public static CargoDescription CollectionRewardCargo21 { get; }

	public static CargoDescription CollectionRewardCargo22 { get; }

	public static CargoDescription CollectionRewardCargo23 { get; }

	public static CargoDescription CollectionRewardCargo24 { get; }

	public static CargoDescription CollectionRewardCargo25 { get; }

	public static CargoDescription CollectionRewardCargo26 { get; }

	public static CargoDescription CollectionRewardCargo27 { get; }

	public static CargoDescription CollectionRewardCargo28 { get; }

	public static CargoDescription CollectionRewardCargo29 { get; }

	public static CargoDescription CollectionRewardCargo3 { get; }

	public static CargoDescription CollectionRewardCargo30 { get; }

	public static CargoDescription CollectionRewardCargo31 { get; }

	public static CargoDescription CollectionRewardCargo32 { get; }

	public static CargoDescription CollectionRewardCargo33 { get; }

	public static CargoDescription CollectionRewardCargo4 { get; }

	public static CargoDescription CollectionRewardCargo5 { get; }

	public static CargoDescription CollectionRewardCargo6 { get; }

	public static CargoDescription CollectionRewardCargo7 { get; }

	public static CargoDescription CollectionRewardCargo8 { get; }

	public static CargoDescription CollectionRewardCargo9 { get; }

	public static CargoDescription DrugsBag0 { get; }

	public static CargoDescription DrugsBag1 { get; }

	public static CargoDescription DrugsBag2 { get; }

	public static CargoDescription HardCrystal1 { get; }

	public static CargoDescription HardCrystal2 { get; }

	public static CargoDescription HardCrystal3 { get; }

	public static CargoDescription Reagents1 { get; }

	public static CargoDescription Reagents2 { get; }

	public static CargoDescription SoftCrystal1 { get; }

	public static CargoDescription SoftCrystal2 { get; }

	public static CargoDescription SoftCrystal3 { get; }

	public static CargoDescription Suitcase { get; }

	public static CargoDescription Suitcase2 { get; }

	public static CargoDescription Suitcase3 { get; }

	public static CargoDescription ValuableCargo { get; }

	public static CargoDescription WeaponBox1 { get; }

	private static CargoDescription New(string id, RarityItem rare, long takeTime, int arrestCoinsReward, int exchangeCoinsReward, CargoWorkbenchTypeDescription openWorkbenchType, long openTime, CargoCarryType carryType, bool breakBreakableCollidersOnFalling, int exchangeCumulativePoints, long exchangeTime, Func<CargoDescription> exchangeCargoFunc, Func<CargoDescription> improvedExchangeCargoFunc, Func<CumulativeCargoDescription> cumulativeCargoFunc, Func<CargoProductionWorkbenchRecipeDescription> cargoProductionWorkbenchRecipeFunc, Func<CargoChargeWorkbenchTypeDescription> cargoChargeWorkbenchTypeFunc, Func<ChargedCargoCollectRewardDescription> chargedCargoCollectRewardFunc)
	{
		return null;
	}
}
