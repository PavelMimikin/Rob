using System;
using Models.Models.CarUpgradesHolderModel;
using Models.References.Builder;
using Models.References.Car;
using Models.References.Car.Upgrades;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoExchangeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.Collection;
using Models.References.Cop;
using Models.References.CryptoFarm;
using Models.References.DefenseBlock;
using Models.References.FirstAidCabinet;
using Models.References.Helicopter;
using Models.References.MoneyWorkbench;
using Models.References.Roulette;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.Weapon;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class InventoryItemDescription : MyEnumItem
{
	public InventoryItemType Type { get; }

	public InventoryItemCellsSize CellsSize { get; }

	public int StackSize { get; }

	public RarityItem Rarity { get; }

	public bool IsStackable { get; }

	public bool IsConsumable => false;

	public Func<UsableItemDescription> UsableItemFunc { get; }

	public UsableItemDescription UsableItem => null;

	public bool IsUsable => false;

	public Func<ThrowableItemDescription> ThrowableItemFunc { get; }

	public ThrowableItemDescription ThrowableItem => null;

	public bool IsThrowable => false;

	public bool IsPocketItem => false;

	public Func<ArmorDescription> ArmorFunc { get; }

	public ArmorDescription Armor => null;

	public bool IsVest => false;

	public Func<WeaponDescription> WeaponFunc { get; }

	public WeaponDescription Weapon => null;

	public bool IsWeapon => false;

	public int InventoryLines { get; }

	public bool IsBackpack { get; }

	public int PocketCount { get; }

	public bool IsBelt { get; }

	public bool IsEquip => false;

	public bool IsEquipNotWeapon => false;

	public Func<AmmoDescription> AmmoFunc { get; }

	public AmmoDescription Ammo => null;

	public bool IsAmmo => false;

	public bool IsKey { get; }

	public Func<int> BasePriceFunc { get; }

	public int BasePrice => 0;

	public Func<InventoryItemSellPriceModifier> SellPriceModifierFunc { get; }

	public InventoryItemSellPriceModifier SellPriceModifier => null;

	public Func<int> SellPriceFunc { get; }

	public int SellPrice => 0;

	public int Durability { get; }

	public bool HasDurability { get; }

	public bool IsSellAvailable { get; }

	public bool IsCar => false;

	public bool IsHelicopter => false;

	public Func<CarSlotDescription> CarFunc { get; }

	public CarSlotDescription Car => null;

	public Func<HelicopterSlotDescription> HelicopterFunc { get; }

	public HelicopterSlotDescription Helicopter => null;

	public Func<MainBuildingDescription> MainBuildingDescriptionFunc { get; }

	public MainBuildingDescription MainBuildingDescription => null;

	public Func<CompoundWallDescription> CompoundWallDescriptionFunc { get; }

	public CompoundWallDescription CompoundWallDescription => null;

	public Func<OutbuildingDescription> OutbuildingDescriptionFunc { get; }

	public OutbuildingDescription OutbuildingDescription => null;

	public Func<CollectionTableDescription> CollectionTableFunc { get; }

	public CollectionTableDescription CollectionTable => null;

	public Func<CargoOpenWorkbenchDescription> CargoOpenWorkbenchDescriptionFunc { get; }

	public CargoOpenWorkbenchDescription CargoOpenWorkbenchDescription => null;

	public Func<CargoExchangeWorkbenchDescription> CargoExchangeWorkbenchDescriptionFunc { get; }

	public CargoExchangeWorkbenchDescription CargoExchangeWorkbenchDescription => null;

	public Func<CargoChargeWorkbenchDescription> CargoChargeWorkbenchDescriptionFunc { get; }

	public CargoChargeWorkbenchDescription CargoChargeWorkbenchDescription => null;

	public Func<StorageDescription> StorageDescriptionFunc { get; }

	public StorageDescription StorageDescription => null;

	public Func<ShelvingDescription> ShelvingDescriptionFunc { get; }

	public ShelvingDescription ShelvingDescription => null;

	public Func<CargoOpenWorkbenchUpgradeDescription> CargoOpenWorkbenchUpgradeDescriptionFunc { get; }

	public CargoOpenWorkbenchUpgradeDescription CargoOpenWorkbenchUpgradeDescription => null;

	public Func<CargoExchangeWorkbenchUpgradeDescription> CargoExchangeWorkbenchUpgradeDescriptionFunc { get; }

	public CargoExchangeWorkbenchUpgradeDescription CargoExchangeWorkbenchUpgradeDescription => null;

	public Func<CollectionTableUpgradeSlotDescription> CollectionTableUpgradeSlotDescriptionFunc { get; }

	public CollectionTableUpgradeSlotDescription CollectionTableUpgradeSlotDescription => null;

	public Func<MoneyWorkbenchUpgradeDescription> MoneyWorkbenchUpgradeDescriptionFunc { get; }

	public MoneyWorkbenchUpgradeDescription MoneyWorkbenchUpgradeDescription => null;

	public Func<AlarmCarUpgradeDescription> AlarmCarUpgradeDescriptionFunc { get; }

	public AlarmCarUpgradeDescription AlarmCarUpgradeDescription => null;

	public Func<PoliceRadioCarUpgradeDescription> PoliceRadioCarUpgradeDescriptionFunc { get; }

	public PoliceRadioCarUpgradeDescription PoliceRadioCarUpgradeDescription => null;

	public Func<HornCarUpgradeDescription> HornCarUpgradeDescriptionFunc { get; }

	public HornCarUpgradeDescription HornCarUpgradeDescription => null;

	public Func<EcuCarUpgradeDescription> EcuCarUpgradeDescriptionFunc { get; }

	public EcuCarUpgradeDescription EcuCarUpgradeDescription => null;

	public Func<TurbochargerCarUpgradeDescription> TurbochargerCarUpgradeDescriptionFunc { get; }

	public TurbochargerCarUpgradeDescription TurbochargerCarUpgradeDescription => null;

	public Func<EngineCoolingCarUpgradeDescription> EngineCoolingCarUpgradeDescriptionFunc { get; }

	public EngineCoolingCarUpgradeDescription EngineCoolingCarUpgradeDescription => null;

	public Func<NitroCarUpgradeDescription> NitroCarUpgradeDescriptionFunc { get; }

	public NitroCarUpgradeDescription NitroCarUpgradeDescription => null;

	public Func<SuspensionCarUpgradeDescription> SuspensionCarUpgradeDescriptionFunc { get; }

	public SuspensionCarUpgradeDescription SuspensionCarUpgradeDescription => null;

	public Func<SteeringRackCarUpgradeDescription> SteeringRackCarUpgradeDescriptionFunc { get; }

	public SteeringRackCarUpgradeDescription SteeringRackCarUpgradeDescription => null;

	public Func<TrunkInventoryCarUpgradeDescription> TrunkInventoryCarUpgradeDescriptionFunc { get; }

	public TrunkInventoryCarUpgradeDescription TrunkInventoryCarUpgradeDescription => null;

	public Func<TrunkCargoInventoryCarUpgradeDescription> TrunkCargoInventoryCarUpgradeDescriptionFunc { get; }

	public TrunkCargoInventoryCarUpgradeDescription TrunkCargoInventoryCarUpgradeDescription => null;

	public bool HasArmorOrAmmo => false;

	public Func<CumulativeItemDescription> CumulativeItemDescriptionFunc { get; }

	public CumulativeItemDescription CumulativeItemDescription => null;

	public bool HasCumulativePoints => false;

	public Func<DefenseBlockDefenseModuleDescription> DefenseBlockDefenseModuleDescriptionFunc { get; }

	public DefenseBlockDefenseModuleDescription DefenseBlockDefenseModuleDescription => null;

	public Func<DefenseBlockSpecialModuleDescription> DefenseBlockSpecialModuleDescriptionFunc { get; }

	public DefenseBlockSpecialModuleDescription DefenseBlockSpecialModuleDescription => null;

	public Func<PlotBuildingDecoderDescription> PlotBuildingDecoderDescriptionFunc { get; }

	public PlotBuildingDecoderDescription PlotBuildingDecoderDescription => null;

	public bool IsDecoder => false;

	public Func<FirstAidCabinetDescription> FirstAidCabinetDescriptionFunc { get; }

	public FirstAidCabinetDescription FirstAidCabinetDescription => null;

	public Func<BillOfSaleDescription> BillOfSaleDescriptionFunc { get; }

	public BillOfSaleDescription BillOfSaleDescription => null;

	public Func<PoliceBadgeDescription> PoliceBadgeDescriptionFunc { get; }

	public PoliceBadgeDescription PoliceBadgeDescription => null;

	public bool IsPoliceBadge => false;

	public Func<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionFunc { get; }

	public CargoProductionWorkbenchDescription CargoProductionWorkbenchDescription => null;

	public Func<CargoProductionWorkbenchResultWeightsUpgradeDescription> CargoProductionWorkbenchResultWeightsUpgradeDescriptionFunc { get; }

	public CargoProductionWorkbenchResultWeightsUpgradeDescription CargoProductionWorkbenchResultWeightsUpgradeDescription => null;

	public Func<CargoChargeWorkbenchSpeedupUpgradeDescription> CargoChargeWorkbenchSpeedupUpgradeDescriptionFunc { get; }

	public CargoChargeWorkbenchSpeedupUpgradeDescription CargoChargeWorkbenchSpeedupUpgradeDescription => null;

	public Func<CryptoWorkbenchDescription> CryptoWorkbenchDescriptionFunc { get; }

	public CryptoWorkbenchDescription CryptoWorkbenchDescription => null;

	public Func<VideoCardDescription> VideoCardDescriptionFunc { get; }

	public VideoCardDescription VideoCardDescription => null;

	public Func<CryptoWorkbenchEfficiencyUpgradeDescription> CryptoWorkbenchEfficiencyUpgradeDescriptionFunc { get; }

	public CryptoWorkbenchEfficiencyUpgradeDescription CryptoWorkbenchEfficiencyUpgradeDescription => null;

	public Func<CryptoWorkbenchSpeedupUpgradeDescription> CryptoWorkbenchSpeedupUpgradeDescriptionFunc { get; }

	public CryptoWorkbenchSpeedupUpgradeDescription CryptoWorkbenchSpeedupUpgradeDescription => null;

	public Func<RouletteChipDescription> RouletteChipDescriptionFunc { get; }

	public RouletteChipDescription RouletteChipDescription => null;

	public bool IsRouletteChip => false;

	public Func<BoltCutterDescription> BoltCutterDescriptionFunc { get; }

	public BoltCutterDescription BoltCutterDescription => null;

	public bool IsBoltCutter => false;

	public ICarUpgradeDescription CarUpgradeDescription => null;

	public CarUpgradesHolderTypeDescription CarUpgradesHolderTypeDescription => null;

	public InventoryItemDescription(string id, int index, InventoryItemType type, InventoryItemCellsSize cellsSize, int basePrice, Func<InventoryItemSellPriceModifier> sellPriceModifierFunc, int stackSize, RarityItem rarity, bool isSellAvailable, int inventoryLines, int pocketCount, bool isKey, int durability, Func<UsableItemDescription> usableItemFunc, Func<ThrowableItemDescription> throwableItemFunc, Func<ArmorDescription> armorFunc, Func<WeaponDescription> weaponFunc, Func<AmmoDescription> ammoFunc, Func<CarSlotDescription> carFunc, Func<HelicopterSlotDescription> helicopterFunc, Func<MainBuildingDescription> mainBuildingDescriptionFunc, Func<CompoundWallDescription> compoundWallDescriptionFunc, Func<OutbuildingDescription> outbuildingDescriptionFunc, Func<CollectionTableDescription> collectionTableFunc, Func<CargoOpenWorkbenchDescription> cargoOpenWorkbenchDescriptionFunc, Func<CargoExchangeWorkbenchDescription> cargoExchangeWorkbenchDescriptionFunc, Func<CargoChargeWorkbenchDescription> cargoChargeWorkbenchDescriptionFunc, Func<StorageDescription> storageDescriptionFunc, Func<ShelvingDescription> shelvingDescriptionFunc, Func<CargoOpenWorkbenchUpgradeDescription> cargoOpenWorkbenchUpgradeDescriptionFunc, Func<CargoExchangeWorkbenchUpgradeDescription> cargoExchangeWorkbenchUpgradeDescriptionFunc, Func<CollectionTableUpgradeSlotDescription> collectionTableUpgradeSlotDescriptionFunc, Func<MoneyWorkbenchUpgradeDescription> moneyWorkbenchUpgradeDescriptionFunc, Func<AlarmCarUpgradeDescription> alarmCarUpgradeDescriptionFunc, Func<PoliceRadioCarUpgradeDescription> policeRadioCarUpgradeDescriptionFunc, Func<HornCarUpgradeDescription> hornCarUpgradeDescriptionFunc, Func<EcuCarUpgradeDescription> ecuCarUpgradeDescriptionFunc, Func<TurbochargerCarUpgradeDescription> turbochargerCarUpgradeDescriptionFunc, Func<EngineCoolingCarUpgradeDescription> engineCoolingCarUpgradeDescriptionFunc, Func<NitroCarUpgradeDescription> nitroCarUpgradeDescriptionFunc, Func<SuspensionCarUpgradeDescription> suspensionCarUpgradeDescriptionFunc, Func<SteeringRackCarUpgradeDescription> steeringRackCarUpgradeDescriptionFunc, Func<TrunkInventoryCarUpgradeDescription> trunkInventoryCarUpgradeDescriptionFunc, Func<TrunkCargoInventoryCarUpgradeDescription> trunkCargoInventoryCarUpgradeDescriptionFunc, Func<CumulativeItemDescription> cumulativeItemDescriptionFunc, Func<DefenseBlockDefenseModuleDescription> defenseBlockDefenseModuleDescriptionFunc, Func<DefenseBlockSpecialModuleDescription> defenseBlockSpecialModuleDescriptionFunc, Func<PlotBuildingDecoderDescription> plotBuildingDecoderDescriptionFunc, Func<FirstAidCabinetDescription> firstAidCabinetDescriptionFunc, Func<BillOfSaleDescription> billOfSaleDescriptionFunc, Func<PoliceBadgeDescription> policeBadgeDescriptionFunc, Func<CryptoWorkbenchDescription> cryptoWorkbenchDescriptionFunc, Func<VideoCardDescription> videoCardDescriptionFunc, Func<CryptoWorkbenchEfficiencyUpgradeDescription> cryptoWorkbenchEfficiencyUpgradeDescriptionFunc, Func<CryptoWorkbenchSpeedupUpgradeDescription> cryptoWorkbenchSpeedupUpgradeDescriptionFunc, Func<CargoProductionWorkbenchDescription> cargoProductionWorkbenchDescriptionFunc, Func<CargoProductionWorkbenchResultWeightsUpgradeDescription> cargoProductionWorkbenchResultWeightsUpgradeDescriptionFunc, Func<CargoChargeWorkbenchSpeedupUpgradeDescription> cargoChargeWorkbenchSpeedupUpgradeDescriptionFunc, Func<RouletteChipDescription> rouletteChipDescriptionFunc, Func<BoltCutterDescription> boltCutterDescriptionFunc)
		: base(null, 0)
	{
	}
}
