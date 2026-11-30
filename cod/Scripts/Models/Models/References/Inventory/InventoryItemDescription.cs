using System;
using System.Runtime.CompilerServices;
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

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class InventoryItemDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly InventoryItemType _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryItemCellsSize _003CCellsSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CStackSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RarityItem _003CRarity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsStackable_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<UsableItemDescription> _003CUsableItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<ThrowableItemDescription> _003CThrowableItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<ArmorDescription> _003CArmorFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<WeaponDescription> _003CWeaponFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CInventoryLines_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsBackpack_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPocketCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsBelt_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<AmmoDescription> _003CAmmoFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsKey_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<int> _003CBasePriceFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemSellPriceModifier> _003CSellPriceModifierFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<int> _003CSellPriceFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDurability_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasDurability_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsSellAvailable_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarSlotDescription> _003CCarFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<HelicopterSlotDescription> _003CHelicopterFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<MainBuildingDescription> _003CMainBuildingDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CompoundWallDescription> _003CCompoundWallDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<OutbuildingDescription> _003COutbuildingDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CollectionTableDescription> _003CCollectionTableFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoOpenWorkbenchDescription> _003CCargoOpenWorkbenchDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoExchangeWorkbenchDescription> _003CCargoExchangeWorkbenchDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoChargeWorkbenchDescription> _003CCargoChargeWorkbenchDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<StorageDescription> _003CStorageDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<ShelvingDescription> _003CShelvingDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoOpenWorkbenchUpgradeDescription> _003CCargoOpenWorkbenchUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoExchangeWorkbenchUpgradeDescription> _003CCargoExchangeWorkbenchUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CollectionTableUpgradeSlotDescription> _003CCollectionTableUpgradeSlotDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<MoneyWorkbenchUpgradeDescription> _003CMoneyWorkbenchUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<AlarmCarUpgradeDescription> _003CAlarmCarUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<PoliceRadioCarUpgradeDescription> _003CPoliceRadioCarUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<HornCarUpgradeDescription> _003CHornCarUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<EcuCarUpgradeDescription> _003CEcuCarUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<TurbochargerCarUpgradeDescription> _003CTurbochargerCarUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<EngineCoolingCarUpgradeDescription> _003CEngineCoolingCarUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<NitroCarUpgradeDescription> _003CNitroCarUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<SuspensionCarUpgradeDescription> _003CSuspensionCarUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<SteeringRackCarUpgradeDescription> _003CSteeringRackCarUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<TrunkInventoryCarUpgradeDescription> _003CTrunkInventoryCarUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<TrunkCargoInventoryCarUpgradeDescription> _003CTrunkCargoInventoryCarUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CumulativeItemDescription> _003CCumulativeItemDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<DefenseBlockDefenseModuleDescription> _003CDefenseBlockDefenseModuleDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<DefenseBlockSpecialModuleDescription> _003CDefenseBlockSpecialModuleDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<PlotBuildingDecoderDescription> _003CPlotBuildingDecoderDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<FirstAidCabinetDescription> _003CFirstAidCabinetDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BillOfSaleDescription> _003CBillOfSaleDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<PoliceBadgeDescription> _003CPoliceBadgeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoProductionWorkbenchDescription> _003CCargoProductionWorkbenchDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoProductionWorkbenchResultWeightsUpgradeDescription> _003CCargoProductionWorkbenchResultWeightsUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoChargeWorkbenchSpeedupUpgradeDescription> _003CCargoChargeWorkbenchSpeedupUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CryptoWorkbenchDescription> _003CCryptoWorkbenchDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<VideoCardDescription> _003CVideoCardDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CryptoWorkbenchEfficiencyUpgradeDescription> _003CCryptoWorkbenchEfficiencyUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CryptoWorkbenchSpeedupUpgradeDescription> _003CCryptoWorkbenchSpeedupUpgradeDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<RouletteChipDescription> _003CRouletteChipDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BoltCutterDescription> _003CBoltCutterDescriptionFunc_003Ek__BackingField;

		public InventoryItemType Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public InventoryItemCellsSize CellsSize
		{
			[CompilerGenerated]
			get
			{
				return _003CCellsSize_003Ek__BackingField;
			}
		}

		public int StackSize
		{
			[CompilerGenerated]
			get
			{
				return _003CStackSize_003Ek__BackingField;
			}
		}

		public RarityItem Rarity
		{
			[CompilerGenerated]
			get
			{
				return _003CRarity_003Ek__BackingField;
			}
		}

		public bool IsStackable
		{
			[CompilerGenerated]
			get
			{
				return _003CIsStackable_003Ek__BackingField;
			}
		}

		public bool IsConsumable
		{
			get
			{
				return false;
			}
		}

		public Func<UsableItemDescription> UsableItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CUsableItemFunc_003Ek__BackingField;
			}
		}

		public UsableItemDescription UsableItem
		{
			get
			{
				return null;
			}
		}

		public bool IsUsable
		{
			get
			{
				return false;
			}
		}

		public Func<ThrowableItemDescription> ThrowableItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CThrowableItemFunc_003Ek__BackingField;
			}
		}

		public ThrowableItemDescription ThrowableItem
		{
			get
			{
				return null;
			}
		}

		public bool IsThrowable
		{
			get
			{
				return false;
			}
		}

		public bool IsPocketItem
		{
			get
			{
				return false;
			}
		}

		public Func<ArmorDescription> ArmorFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CArmorFunc_003Ek__BackingField;
			}
		}

		public ArmorDescription Armor
		{
			get
			{
				return null;
			}
		}

		public bool IsVest
		{
			get
			{
				return false;
			}
		}

		public Func<WeaponDescription> WeaponFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponFunc_003Ek__BackingField;
			}
		}

		public WeaponDescription Weapon
		{
			get
			{
				return null;
			}
		}

		public bool IsWeapon
		{
			get
			{
				return false;
			}
		}

		public int InventoryLines
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryLines_003Ek__BackingField;
			}
		}

		public bool IsBackpack
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBackpack_003Ek__BackingField;
			}
		}

		public int PocketCount
		{
			[CompilerGenerated]
			get
			{
				return _003CPocketCount_003Ek__BackingField;
			}
		}

		public bool IsBelt
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBelt_003Ek__BackingField;
			}
		}

		public bool IsEquip
		{
			get
			{
				return false;
			}
		}

		public bool IsEquipNotWeapon
		{
			get
			{
				return false;
			}
		}

		public Func<AmmoDescription> AmmoFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CAmmoFunc_003Ek__BackingField;
			}
		}

		public AmmoDescription Ammo
		{
			get
			{
				return null;
			}
		}

		public bool IsAmmo
		{
			get
			{
				return false;
			}
		}

		public bool IsKey
		{
			[CompilerGenerated]
			get
			{
				return _003CIsKey_003Ek__BackingField;
			}
		}

		public Func<int> BasePriceFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBasePriceFunc_003Ek__BackingField;
			}
		}

		public int BasePrice
		{
			get
			{
				return 0;
			}
		}

		public Func<InventoryItemSellPriceModifier> SellPriceModifierFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSellPriceModifierFunc_003Ek__BackingField;
			}
		}

		public InventoryItemSellPriceModifier SellPriceModifier
		{
			get
			{
				return null;
			}
		}

		public Func<int> SellPriceFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSellPriceFunc_003Ek__BackingField;
			}
		}

		public int SellPrice
		{
			get
			{
				return 0;
			}
		}

		public int Durability
		{
			[CompilerGenerated]
			get
			{
				return _003CDurability_003Ek__BackingField;
			}
		}

		public bool HasDurability
		{
			[CompilerGenerated]
			get
			{
				return _003CHasDurability_003Ek__BackingField;
			}
		}

		public bool IsSellAvailable
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSellAvailable_003Ek__BackingField;
			}
		}

		public bool IsCar
		{
			get
			{
				return false;
			}
		}

		public bool IsHelicopter
		{
			get
			{
				return false;
			}
		}

		public Func<CarSlotDescription> CarFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCarFunc_003Ek__BackingField;
			}
		}

		public CarSlotDescription Car
		{
			get
			{
				return null;
			}
		}

		public Func<HelicopterSlotDescription> HelicopterFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterFunc_003Ek__BackingField;
			}
		}

		public HelicopterSlotDescription Helicopter
		{
			get
			{
				return null;
			}
		}

		public Func<MainBuildingDescription> MainBuildingDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingDescriptionFunc_003Ek__BackingField;
			}
		}

		public MainBuildingDescription MainBuildingDescription
		{
			get
			{
				return null;
			}
		}

		public Func<CompoundWallDescription> CompoundWallDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallDescriptionFunc_003Ek__BackingField;
			}
		}

		public CompoundWallDescription CompoundWallDescription
		{
			get
			{
				return null;
			}
		}

		public Func<OutbuildingDescription> OutbuildingDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingDescriptionFunc_003Ek__BackingField;
			}
		}

		public OutbuildingDescription OutbuildingDescription
		{
			get
			{
				return null;
			}
		}

		public Func<CollectionTableDescription> CollectionTableFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionTableFunc_003Ek__BackingField;
			}
		}

		public CollectionTableDescription CollectionTable
		{
			get
			{
				return null;
			}
		}

		public Func<CargoOpenWorkbenchDescription> CargoOpenWorkbenchDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoOpenWorkbenchDescriptionFunc_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchDescription CargoOpenWorkbenchDescription
		{
			get
			{
				return null;
			}
		}

		public Func<CargoExchangeWorkbenchDescription> CargoExchangeWorkbenchDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbenchDescriptionFunc_003Ek__BackingField;
			}
		}

		public CargoExchangeWorkbenchDescription CargoExchangeWorkbenchDescription
		{
			get
			{
				return null;
			}
		}

		public Func<CargoChargeWorkbenchDescription> CargoChargeWorkbenchDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenchDescriptionFunc_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchDescription CargoChargeWorkbenchDescription
		{
			get
			{
				return null;
			}
		}

		public Func<StorageDescription> StorageDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CStorageDescriptionFunc_003Ek__BackingField;
			}
		}

		public StorageDescription StorageDescription
		{
			get
			{
				return null;
			}
		}

		public Func<ShelvingDescription> ShelvingDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CShelvingDescriptionFunc_003Ek__BackingField;
			}
		}

		public ShelvingDescription ShelvingDescription
		{
			get
			{
				return null;
			}
		}

		public Func<CargoOpenWorkbenchUpgradeDescription> CargoOpenWorkbenchUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoOpenWorkbenchUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchUpgradeDescription CargoOpenWorkbenchUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<CargoExchangeWorkbenchUpgradeDescription> CargoExchangeWorkbenchUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbenchUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public CargoExchangeWorkbenchUpgradeDescription CargoExchangeWorkbenchUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<CollectionTableUpgradeSlotDescription> CollectionTableUpgradeSlotDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionTableUpgradeSlotDescriptionFunc_003Ek__BackingField;
			}
		}

		public CollectionTableUpgradeSlotDescription CollectionTableUpgradeSlotDescription
		{
			get
			{
				return null;
			}
		}

		public Func<MoneyWorkbenchUpgradeDescription> MoneyWorkbenchUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CMoneyWorkbenchUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public MoneyWorkbenchUpgradeDescription MoneyWorkbenchUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<AlarmCarUpgradeDescription> AlarmCarUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CAlarmCarUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public AlarmCarUpgradeDescription AlarmCarUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<PoliceRadioCarUpgradeDescription> PoliceRadioCarUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceRadioCarUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public PoliceRadioCarUpgradeDescription PoliceRadioCarUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<HornCarUpgradeDescription> HornCarUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CHornCarUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public HornCarUpgradeDescription HornCarUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<EcuCarUpgradeDescription> EcuCarUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CEcuCarUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public EcuCarUpgradeDescription EcuCarUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<TurbochargerCarUpgradeDescription> TurbochargerCarUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTurbochargerCarUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public TurbochargerCarUpgradeDescription TurbochargerCarUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<EngineCoolingCarUpgradeDescription> EngineCoolingCarUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CEngineCoolingCarUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public EngineCoolingCarUpgradeDescription EngineCoolingCarUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<NitroCarUpgradeDescription> NitroCarUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CNitroCarUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public NitroCarUpgradeDescription NitroCarUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<SuspensionCarUpgradeDescription> SuspensionCarUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionCarUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public SuspensionCarUpgradeDescription SuspensionCarUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<SteeringRackCarUpgradeDescription> SteeringRackCarUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSteeringRackCarUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public SteeringRackCarUpgradeDescription SteeringRackCarUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<TrunkInventoryCarUpgradeDescription> TrunkInventoryCarUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkInventoryCarUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public TrunkInventoryCarUpgradeDescription TrunkInventoryCarUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<TrunkCargoInventoryCarUpgradeDescription> TrunkCargoInventoryCarUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkCargoInventoryCarUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public TrunkCargoInventoryCarUpgradeDescription TrunkCargoInventoryCarUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public bool HasArmorOrAmmo
		{
			get
			{
				return false;
			}
		}

		public Func<CumulativeItemDescription> CumulativeItemDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCumulativeItemDescriptionFunc_003Ek__BackingField;
			}
		}

		public CumulativeItemDescription CumulativeItemDescription
		{
			get
			{
				return null;
			}
		}

		public bool HasCumulativePoints
		{
			get
			{
				return false;
			}
		}

		public Func<DefenseBlockDefenseModuleDescription> DefenseBlockDefenseModuleDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlockDefenseModuleDescriptionFunc_003Ek__BackingField;
			}
		}

		public DefenseBlockDefenseModuleDescription DefenseBlockDefenseModuleDescription
		{
			get
			{
				return null;
			}
		}

		public Func<DefenseBlockSpecialModuleDescription> DefenseBlockSpecialModuleDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlockSpecialModuleDescriptionFunc_003Ek__BackingField;
			}
		}

		public DefenseBlockSpecialModuleDescription DefenseBlockSpecialModuleDescription
		{
			get
			{
				return null;
			}
		}

		public Func<PlotBuildingDecoderDescription> PlotBuildingDecoderDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotBuildingDecoderDescriptionFunc_003Ek__BackingField;
			}
		}

		public PlotBuildingDecoderDescription PlotBuildingDecoderDescription
		{
			get
			{
				return null;
			}
		}

		public bool IsDecoder
		{
			get
			{
				return false;
			}
		}

		public Func<FirstAidCabinetDescription> FirstAidCabinetDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstAidCabinetDescriptionFunc_003Ek__BackingField;
			}
		}

		public FirstAidCabinetDescription FirstAidCabinetDescription
		{
			get
			{
				return null;
			}
		}

		public Func<BillOfSaleDescription> BillOfSaleDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBillOfSaleDescriptionFunc_003Ek__BackingField;
			}
		}

		public BillOfSaleDescription BillOfSaleDescription
		{
			get
			{
				return null;
			}
		}

		public Func<PoliceBadgeDescription> PoliceBadgeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceBadgeDescriptionFunc_003Ek__BackingField;
			}
		}

		public PoliceBadgeDescription PoliceBadgeDescription
		{
			get
			{
				return null;
			}
		}

		public bool IsPoliceBadge
		{
			get
			{
				return false;
			}
		}

		public Func<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchDescriptionFunc_003Ek__BackingField;
			}
		}

		public CargoProductionWorkbenchDescription CargoProductionWorkbenchDescription
		{
			get
			{
				return null;
			}
		}

		public Func<CargoProductionWorkbenchResultWeightsUpgradeDescription> CargoProductionWorkbenchResultWeightsUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchResultWeightsUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public CargoProductionWorkbenchResultWeightsUpgradeDescription CargoProductionWorkbenchResultWeightsUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<CargoChargeWorkbenchSpeedupUpgradeDescription> CargoChargeWorkbenchSpeedupUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenchSpeedupUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchSpeedupUpgradeDescription CargoChargeWorkbenchSpeedupUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<CryptoWorkbenchDescription> CryptoWorkbenchDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbenchDescriptionFunc_003Ek__BackingField;
			}
		}

		public CryptoWorkbenchDescription CryptoWorkbenchDescription
		{
			get
			{
				return null;
			}
		}

		public Func<VideoCardDescription> VideoCardDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CVideoCardDescriptionFunc_003Ek__BackingField;
			}
		}

		public VideoCardDescription VideoCardDescription
		{
			get
			{
				return null;
			}
		}

		public Func<CryptoWorkbenchEfficiencyUpgradeDescription> CryptoWorkbenchEfficiencyUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbenchEfficiencyUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public CryptoWorkbenchEfficiencyUpgradeDescription CryptoWorkbenchEfficiencyUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<CryptoWorkbenchSpeedupUpgradeDescription> CryptoWorkbenchSpeedupUpgradeDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbenchSpeedupUpgradeDescriptionFunc_003Ek__BackingField;
			}
		}

		public CryptoWorkbenchSpeedupUpgradeDescription CryptoWorkbenchSpeedupUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public Func<RouletteChipDescription> RouletteChipDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CRouletteChipDescriptionFunc_003Ek__BackingField;
			}
		}

		public RouletteChipDescription RouletteChipDescription
		{
			get
			{
				return null;
			}
		}

		public bool IsRouletteChip
		{
			get
			{
				return false;
			}
		}

		public Func<BoltCutterDescription> BoltCutterDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBoltCutterDescriptionFunc_003Ek__BackingField;
			}
		}

		public BoltCutterDescription BoltCutterDescription
		{
			get
			{
				return null;
			}
		}

		public bool IsBoltCutter
		{
			get
			{
				return false;
			}
		}

		public ICarUpgradeDescription CarUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public CarUpgradesHolderTypeDescription CarUpgradesHolderTypeDescription
		{
			get
			{
				return null;
			}
		}

		public InventoryItemDescription(string id, int index, InventoryItemType type, InventoryItemCellsSize cellsSize, int basePrice, Func<InventoryItemSellPriceModifier> sellPriceModifierFunc, int stackSize, RarityItem rarity, bool isSellAvailable, int inventoryLines, int pocketCount, bool isKey, int durability, Func<UsableItemDescription> usableItemFunc, Func<ThrowableItemDescription> throwableItemFunc, Func<ArmorDescription> armorFunc, Func<WeaponDescription> weaponFunc, Func<AmmoDescription> ammoFunc, Func<CarSlotDescription> carFunc, Func<HelicopterSlotDescription> helicopterFunc, Func<MainBuildingDescription> mainBuildingDescriptionFunc, Func<CompoundWallDescription> compoundWallDescriptionFunc, Func<OutbuildingDescription> outbuildingDescriptionFunc, Func<CollectionTableDescription> collectionTableFunc, Func<CargoOpenWorkbenchDescription> cargoOpenWorkbenchDescriptionFunc, Func<CargoExchangeWorkbenchDescription> cargoExchangeWorkbenchDescriptionFunc, Func<CargoChargeWorkbenchDescription> cargoChargeWorkbenchDescriptionFunc, Func<StorageDescription> storageDescriptionFunc, Func<ShelvingDescription> shelvingDescriptionFunc, Func<CargoOpenWorkbenchUpgradeDescription> cargoOpenWorkbenchUpgradeDescriptionFunc, Func<CargoExchangeWorkbenchUpgradeDescription> cargoExchangeWorkbenchUpgradeDescriptionFunc, Func<CollectionTableUpgradeSlotDescription> collectionTableUpgradeSlotDescriptionFunc, Func<MoneyWorkbenchUpgradeDescription> moneyWorkbenchUpgradeDescriptionFunc, Func<AlarmCarUpgradeDescription> alarmCarUpgradeDescriptionFunc, Func<PoliceRadioCarUpgradeDescription> policeRadioCarUpgradeDescriptionFunc, Func<HornCarUpgradeDescription> hornCarUpgradeDescriptionFunc, Func<EcuCarUpgradeDescription> ecuCarUpgradeDescriptionFunc, Func<TurbochargerCarUpgradeDescription> turbochargerCarUpgradeDescriptionFunc, Func<EngineCoolingCarUpgradeDescription> engineCoolingCarUpgradeDescriptionFunc, Func<NitroCarUpgradeDescription> nitroCarUpgradeDescriptionFunc, Func<SuspensionCarUpgradeDescription> suspensionCarUpgradeDescriptionFunc, Func<SteeringRackCarUpgradeDescription> steeringRackCarUpgradeDescriptionFunc, Func<TrunkInventoryCarUpgradeDescription> trunkInventoryCarUpgradeDescriptionFunc, Func<TrunkCargoInventoryCarUpgradeDescription> trunkCargoInventoryCarUpgradeDescriptionFunc, Func<CumulativeItemDescription> cumulativeItemDescriptionFunc, Func<DefenseBlockDefenseModuleDescription> defenseBlockDefenseModuleDescriptionFunc, Func<DefenseBlockSpecialModuleDescription> defenseBlockSpecialModuleDescriptionFunc, Func<PlotBuildingDecoderDescription> plotBuildingDecoderDescriptionFunc, Func<FirstAidCabinetDescription> firstAidCabinetDescriptionFunc, Func<BillOfSaleDescription> billOfSaleDescriptionFunc, Func<PoliceBadgeDescription> policeBadgeDescriptionFunc, Func<CryptoWorkbenchDescription> cryptoWorkbenchDescriptionFunc, Func<VideoCardDescription> videoCardDescriptionFunc, Func<CryptoWorkbenchEfficiencyUpgradeDescription> cryptoWorkbenchEfficiencyUpgradeDescriptionFunc, Func<CryptoWorkbenchSpeedupUpgradeDescription> cryptoWorkbenchSpeedupUpgradeDescriptionFunc, Func<CargoProductionWorkbenchDescription> cargoProductionWorkbenchDescriptionFunc, Func<CargoProductionWorkbenchResultWeightsUpgradeDescription> cargoProductionWorkbenchResultWeightsUpgradeDescriptionFunc, Func<CargoChargeWorkbenchSpeedupUpgradeDescription> cargoChargeWorkbenchSpeedupUpgradeDescriptionFunc, Func<RouletteChipDescription> rouletteChipDescriptionFunc, Func<BoltCutterDescription> boltCutterDescriptionFunc)
			: base(null, 0)
		{
		}
	}
}
