using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References;
using Models.References.Achievement;
using Models.References.Builder;
using Models.References.Car.Upgrades;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoExchangeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.CargoWorkbench;
using Models.References.Character.Customizer;
using Models.References.ClanBattle;
using Models.References.Collection;
using Models.References.CryptoFarm;
using Models.References.Debt;
using Models.References.DefenseBlock;
using Models.References.GlobalProgression;
using Models.References.Inventory;
using Models.References.Location;
using Models.References.MoneyWorkbench;
using Models.References.Realm;
using Models.References.RobberAuthority;
using Models.References.Roulette;
using Models.References.VendorTree;
using Models.References.Weapon;

namespace Models.Models
{
	public class ComputedReferences
	{
		[CompilerGenerated]
		private readonly ReplicationComputedConfig _003CReplicationConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleComputedConfig _003CClanBattleConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> _003CMainBuildingCargoWorkbenchSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> _003COutbuildingCargoWorkbenchSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoOpenWorkbenchSlotDescription> _003CCargoOpenWorkbenchSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CustomizationComputedConfig _003CCustomizationConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DebtComputedConfig _003CDebtConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<DefenseBlockModuleSlotDescription> _003CDefenseModuleSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<DefenseBlockModuleSlotDescription> _003CSpecialModuleSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RobberAuthorityConfig _003CRobberAuthorityConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryComputedConfig _003CInventoryConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ComputedCollectionConfig _003CCollectionConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WeaponComputedConfig _003CWeaponConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleComputedConfig _003CVehicleConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PlotBuildingCryptoWorkbenchSlotDescription> _003CPlotBuildingCryptoWorkbenchSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CryptoWorkbenchVideoCardSlotDescription> _003CCryptoWorkbenchVideoCardSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CryptoWorkbenchEfficiencyUpgradeSlotDescription> _003CCryptoWorkbenchEfficiencyUpgradeSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CryptoWorkbenchSpeedupUpgradeSlotDescription> _003CCryptoWorkbenchSpeedupUpgradeSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCargoExchangeWorkbenchMaxAdditionalSlotsPerUpgrade_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoExchangeWorkbenchSlotDescription> _003CCargoExchangeWorkbenchSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription> _003CCargoExchangeWorkbenchSpeedupUpgradeSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription> _003CCargoExchangeWorkbenchAdditionalSlotUpgradeSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoProductionWorkbenchSlotDescription> _003CPlotBuildingCargoProductionWorkbenchSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoProductionWorkbenchResultCargoSlotDescription> _003CCargoProductionWorkbenchResultCargoSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmMapComputedConfig _003CRealmMapConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmParamsComputedConfig _003CRealmParamsConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VendorTreeComputedConfig _003CVendorTreeComputedConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<MoneyWorkbenchSpeedupUpgradeSlotDescription> _003CMoneyWorkbenchSpeedupUpgradeSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ImprisonmentAwardSetDescription> _003CImprisonmentAwardSetDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<TrunkCargoInventoryCarUpgradeSlotDescription> _003CTrunkCargoInventoryCarUpgradeSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<TrunkInventoryCarUpgradeSlotDescription> _003CTrunkInventoryCarUpgradeSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PlotBuildingCargoChargeWorkbenchSlotDescription> _003CPlotBuildingCargoChargeWorkbenchSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RouletteBetComputedConfig _003CRouletteBetComputedConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationsComputedConfig _003CLocationsConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CompoundWallsComputedConfig _003CCompoundWallsConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AchievementComputedConfig _003CAchievementComputedConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryCellsSizeDescription _003CVehicleTrunkMaxCellsSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryCellsSizeDescription _003CVehicleLootCellsSize_003Ek__BackingField;

		public ReplicationComputedConfig ReplicationConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CReplicationConfig_003Ek__BackingField;
			}
		}

		public ClanBattleComputedConfig ClanBattleConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> MainBuildingCargoWorkbenchSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingCargoWorkbenchSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> OutbuildingCargoWorkbenchSlots
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingCargoWorkbenchSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoOpenWorkbenchSlotDescription> CargoOpenWorkbenchSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoOpenWorkbenchSlots_003Ek__BackingField;
			}
		}

		public CustomizationComputedConfig CustomizationConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomizationConfig_003Ek__BackingField;
			}
		}

		public DebtComputedConfig DebtConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CDebtConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<DefenseBlockModuleSlotDescription> DefenseModuleSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseModuleSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<DefenseBlockModuleSlotDescription> SpecialModuleSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CSpecialModuleSlots_003Ek__BackingField;
			}
		}

		public RobberAuthorityConfig RobberAuthorityConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CRobberAuthorityConfig_003Ek__BackingField;
			}
		}

		public InventoryComputedConfig InventoryConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryConfig_003Ek__BackingField;
			}
		}

		public ComputedCollectionConfig CollectionConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionConfig_003Ek__BackingField;
			}
		}

		public WeaponComputedConfig WeaponConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponConfig_003Ek__BackingField;
			}
		}

		public VehicleComputedConfig VehicleConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PlotBuildingCryptoWorkbenchSlotDescription> PlotBuildingCryptoWorkbenchSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotBuildingCryptoWorkbenchSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CryptoWorkbenchVideoCardSlotDescription> CryptoWorkbenchVideoCardSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbenchVideoCardSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CryptoWorkbenchEfficiencyUpgradeSlotDescription> CryptoWorkbenchEfficiencyUpgradeSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbenchEfficiencyUpgradeSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CryptoWorkbenchSpeedupUpgradeSlotDescription> CryptoWorkbenchSpeedupUpgradeSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbenchSpeedupUpgradeSlots_003Ek__BackingField;
			}
		}

		public int CargoExchangeWorkbenchMaxAdditionalSlotsPerUpgrade
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbenchMaxAdditionalSlotsPerUpgrade_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoExchangeWorkbenchSlotDescription> CargoExchangeWorkbenchSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbenchSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription> CargoExchangeWorkbenchSpeedupUpgradeSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbenchSpeedupUpgradeSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription> CargoExchangeWorkbenchAdditionalSlotUpgradeSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbenchAdditionalSlotUpgradeSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoProductionWorkbenchSlotDescription> PlotBuildingCargoProductionWorkbenchSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotBuildingCargoProductionWorkbenchSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoProductionWorkbenchResultCargoSlotDescription> CargoProductionWorkbenchResultCargoSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchResultCargoSlots_003Ek__BackingField;
			}
		}

		public RealmMapComputedConfig RealmMapConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmMapConfig_003Ek__BackingField;
			}
		}

		public RealmParamsComputedConfig RealmParamsConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmParamsConfig_003Ek__BackingField;
			}
		}

		public VendorTreeComputedConfig VendorTreeComputedConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CVendorTreeComputedConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<MoneyWorkbenchSpeedupUpgradeSlotDescription> MoneyWorkbenchSpeedupUpgradeSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CMoneyWorkbenchSpeedupUpgradeSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ImprisonmentAwardSetDescription> ImprisonmentAwardSetDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CImprisonmentAwardSetDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<TrunkCargoInventoryCarUpgradeSlotDescription> TrunkCargoInventoryCarUpgradeSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkCargoInventoryCarUpgradeSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<TrunkInventoryCarUpgradeSlotDescription> TrunkInventoryCarUpgradeSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkInventoryCarUpgradeSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PlotBuildingCargoChargeWorkbenchSlotDescription> PlotBuildingCargoChargeWorkbenchSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotBuildingCargoChargeWorkbenchSlots_003Ek__BackingField;
			}
		}

		public RouletteBetComputedConfig RouletteBetComputedConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CRouletteBetComputedConfig_003Ek__BackingField;
			}
		}

		public LocationsComputedConfig LocationsConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationsConfig_003Ek__BackingField;
			}
		}

		public CompoundWallsComputedConfig CompoundWallsConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallsConfig_003Ek__BackingField;
			}
		}

		public AchievementComputedConfig AchievementComputedConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CAchievementComputedConfig_003Ek__BackingField;
			}
		}

		public InventoryCellsSizeDescription VehicleTrunkMaxCellsSize
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleTrunkMaxCellsSize_003Ek__BackingField;
			}
		}

		public InventoryCellsSizeDescription VehicleLootCellsSize
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleLootCellsSize_003Ek__BackingField;
			}
		}

		public ComputedReferences(References references)
		{
		}
	}
}
