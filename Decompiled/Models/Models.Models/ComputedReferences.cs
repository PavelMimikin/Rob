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

namespace Models.Models;

public class ComputedReferences
{
	public ReplicationComputedConfig ReplicationConfig { get; }

	public ClanBattleComputedConfig ClanBattleConfig { get; }

	public ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> MainBuildingCargoWorkbenchSlots { get; }

	public ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> OutbuildingCargoWorkbenchSlots { get; }

	public ReadOnlyEnum<CargoOpenWorkbenchSlotDescription> CargoOpenWorkbenchSlots { get; }

	public CustomizationComputedConfig CustomizationConfig { get; }

	public DebtComputedConfig DebtConfig { get; }

	public ReadOnlyEnum<DefenseBlockModuleSlotDescription> DefenseModuleSlots { get; }

	public ReadOnlyEnum<DefenseBlockModuleSlotDescription> SpecialModuleSlots { get; }

	public RobberAuthorityConfig RobberAuthorityConfig { get; }

	public InventoryComputedConfig InventoryConfig { get; }

	public ComputedCollectionConfig CollectionConfig { get; }

	public WeaponComputedConfig WeaponConfig { get; }

	public VehicleComputedConfig VehicleConfig { get; }

	public ReadOnlyEnum<PlotBuildingCryptoWorkbenchSlotDescription> PlotBuildingCryptoWorkbenchSlots { get; }

	public ReadOnlyEnum<CryptoWorkbenchVideoCardSlotDescription> CryptoWorkbenchVideoCardSlots { get; }

	public ReadOnlyEnum<CryptoWorkbenchEfficiencyUpgradeSlotDescription> CryptoWorkbenchEfficiencyUpgradeSlots { get; }

	public ReadOnlyEnum<CryptoWorkbenchSpeedupUpgradeSlotDescription> CryptoWorkbenchSpeedupUpgradeSlots { get; }

	public int CargoExchangeWorkbenchMaxAdditionalSlotsPerUpgrade { get; }

	public ReadOnlyEnum<CargoExchangeWorkbenchSlotDescription> CargoExchangeWorkbenchSlots { get; }

	public ReadOnlyEnum<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription> CargoExchangeWorkbenchSpeedupUpgradeSlots { get; }

	public ReadOnlyEnum<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription> CargoExchangeWorkbenchAdditionalSlotUpgradeSlots { get; }

	public ReadOnlyEnum<CargoProductionWorkbenchSlotDescription> PlotBuildingCargoProductionWorkbenchSlots { get; }

	public ReadOnlyEnum<CargoProductionWorkbenchResultCargoSlotDescription> CargoProductionWorkbenchResultCargoSlots { get; }

	public RealmMapComputedConfig RealmMapConfig { get; }

	public RealmParamsComputedConfig RealmParamsConfig { get; }

	public VendorTreeComputedConfig VendorTreeComputedConfig { get; }

	public ReadOnlyEnum<MoneyWorkbenchSpeedupUpgradeSlotDescription> MoneyWorkbenchSpeedupUpgradeSlots { get; }

	public ReadOnlyEnum<ImprisonmentAwardSetDescription> ImprisonmentAwardSetDescriptions { get; }

	public ReadOnlyEnum<TrunkCargoInventoryCarUpgradeSlotDescription> TrunkCargoInventoryCarUpgradeSlots { get; }

	public ReadOnlyEnum<TrunkInventoryCarUpgradeSlotDescription> TrunkInventoryCarUpgradeSlots { get; }

	public ReadOnlyEnum<PlotBuildingCargoChargeWorkbenchSlotDescription> PlotBuildingCargoChargeWorkbenchSlots { get; }

	public RouletteBetComputedConfig RouletteBetComputedConfig { get; }

	public LocationsComputedConfig LocationsConfig { get; }

	public CompoundWallsComputedConfig CompoundWallsConfig { get; }

	public AchievementComputedConfig AchievementComputedConfig { get; }

	public InventoryCellsSizeDescription VehicleTrunkMaxCellsSize { get; }

	public InventoryCellsSizeDescription VehicleLootCellsSize { get; }

	public ComputedReferences(References references)
	{
	}
}
