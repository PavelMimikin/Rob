using Framework.Replication.Enum;
using Models.References.Inventory;
using Models.References.VendorTree;

namespace Models.ReferencesProject.Descriptions.VendorTree;

public static class VendorTreeNodeDescriptions
{
	private static readonly Enum<VendorTreeNodeDescription> _enum;

	public static ReadOnlyEnum<VendorTreeNodeDescription> Enum => null;

	public static VendorTreeNodeDescription FukurouTensa { get; }

	public static VendorTreeNodeDescription CarSuspension2 { get; }

	public static VendorTreeNodeDescription CarSteeringRack1 { get; }

	public static VendorTreeNodeDescription CarSteeringRack2 { get; }

	public static VendorTreeNodeDescription CarEcu1 { get; }

	public static VendorTreeNodeDescription CarEcu2 { get; }

	public static VendorTreeNodeDescription CarEcu3 { get; }

	public static VendorTreeNodeDescription RoyalE { get; }

	public static VendorTreeNodeDescription LonghornWild { get; }

	public static VendorTreeNodeDescription BulettiSoltempra { get; }

	public static VendorTreeNodeDescription CarTurbocharger1 { get; }

	public static VendorTreeNodeDescription CarTurbocharger2 { get; }

	public static VendorTreeNodeDescription CarEngineCooling1 { get; }

	public static VendorTreeNodeDescription CarEngineCooling2 { get; }

	public static VendorTreeNodeDescription LonghornVan { get; }

	public static VendorTreeNodeDescription LonghornTitan { get; }

	public static VendorTreeNodeDescription RoyalJ { get; }

	public static VendorTreeNodeDescription CarPoliceRadio1 { get; }

	public static VendorTreeNodeDescription CarInventory1 { get; }

	public static VendorTreeNodeDescription CarInventory2 { get; }

	public static VendorTreeNodeDescription CarInventory3 { get; }

	public static VendorTreeNodeDescription CarCargo1 { get; }

	public static VendorTreeNodeDescription CarCargo2 { get; }

	public static VendorTreeNodeDescription RomanovR8 { get; }

	public static VendorTreeNodeDescription ActionCamera1Cumulative { get; }

	public static VendorTreeNodeDescription Tablet1Cumulative { get; }

	public static VendorTreeNodeDescription Usb1Cumulative { get; }

	public static VendorTreeNodeDescription Lockpick1 { get; }

	public static VendorTreeNodeDescription StorageLockpick1 { get; }

	public static VendorTreeNodeDescription MiniDrill1 { get; }

	public static VendorTreeNodeDescription DepositBox1Cumulative { get; }

	public static VendorTreeNodeDescription PlotSale1 { get; }

	public static VendorTreeNodeDescription PlotSale2 { get; }

	public static VendorTreeNodeDescription PlotSale3 { get; }

	public static VendorTreeNodeDescription SettlementSale1 { get; }

	public static VendorTreeNodeDescription SettlementSale2 { get; }

	public static VendorTreeNodeDescription SettlementSale3 { get; }

	public static VendorTreeNodeDescription Dp9M1 { get; }

	public static VendorTreeNodeDescription Dp9M2 { get; }

	public static VendorTreeNodeDescription Lbr44M1 { get; }

	public static VendorTreeNodeDescription Lbr44M2 { get; }

	public static VendorTreeNodeDescription Vulture50M1 { get; }

	public static VendorTreeNodeDescription Vulture50M2 { get; }

	public static VendorTreeNodeDescription Harris500M1 { get; }

	public static VendorTreeNodeDescription Harris500M2 { get; }

	public static VendorTreeNodeDescription Harris500M3 { get; }

	public static VendorTreeNodeDescription Ordr12M1 { get; }

	public static VendorTreeNodeDescription Ordr12M2 { get; }

	public static VendorTreeNodeDescription Ordr12M3 { get; }

	public static VendorTreeNodeDescription Tag12kM1 { get; }

	public static VendorTreeNodeDescription Tag12kM2 { get; }

	public static VendorTreeNodeDescription Tag12kM3 { get; }

	public static VendorTreeNodeDescription Mc10M1 { get; }

	public static VendorTreeNodeDescription Mc10M2 { get; }

	public static VendorTreeNodeDescription Mc10M3 { get; }

	public static VendorTreeNodeDescription Jp7M1 { get; }

	public static VendorTreeNodeDescription Jp7M2 { get; }

	public static VendorTreeNodeDescription Jp7M3 { get; }

	public static VendorTreeNodeDescription ApscalarM1 { get; }

	public static VendorTreeNodeDescription ApscalarM2 { get; }

	public static VendorTreeNodeDescription ApscalarM3 { get; }

	public static VendorTreeNodeDescription Kl545M1 { get; }

	public static VendorTreeNodeDescription Kl545M2 { get; }

	public static VendorTreeNodeDescription Kl545M3 { get; }

	public static VendorTreeNodeDescription Rc556M1 { get; }

	public static VendorTreeNodeDescription Rc556M2 { get; }

	public static VendorTreeNodeDescription Rc556M3 { get; }

	public static VendorTreeNodeDescription SrreaperM1 { get; }

	public static VendorTreeNodeDescription SrreaperM2 { get; }

	public static VendorTreeNodeDescription SrreaperM3 { get; }

	public static VendorTreeNodeDescription Backpack2 { get; }

	public static VendorTreeNodeDescription Backpack3 { get; }

	public static VendorTreeNodeDescription Backpack4 { get; }

	public static VendorTreeNodeDescription FlashGrenade1 { get; }

	public static VendorTreeNodeDescription SmokeGrenade1 { get; }

	public static VendorTreeNodeDescription Vest1M1 { get; }

	public static VendorTreeNodeDescription Vest2M1 { get; }

	public static VendorTreeNodeDescription Vest3M1 { get; }

	public static VendorTreeNodeDescription Vest4M1 { get; }

	public static VendorTreeNodeDescription ArmorPlate1 { get; }

	public static VendorTreeNodeDescription ArmorPlate2 { get; }

	public static VendorTreeNodeDescription Belt1 { get; }

	public static VendorTreeNodeDescription Belt2 { get; }

	public static VendorTreeNodeDescription Belt3 { get; }

	public static VendorTreeNodeDescription Belt4 { get; }

	public static VendorTreeNodeDescription Afak1 { get; }

	public static VendorTreeNodeDescription Painkiller1 { get; }

	public static VendorTreeNodeDescription Painkiller2 { get; }

	public static VendorTreeNodeDescription Injector1 { get; }

	public static VendorTreeNodeDescription Injector2 { get; }

	public static VendorTreeNodeDescription Home1 { get; }

	public static VendorTreeNodeDescription Home2 { get; }

	public static VendorTreeNodeDescription Wall2 { get; }

	public static VendorTreeNodeDescription Wall3 { get; }

	public static VendorTreeNodeDescription Wall4 { get; }

	public static VendorTreeNodeDescription DefenseModule1 { get; }

	public static VendorTreeNodeDescription DefenseModule2 { get; }

	public static VendorTreeNodeDescription DefenseModule3 { get; }

	public static VendorTreeNodeDescription ClanAlarm1 { get; }

	public static VendorTreeNodeDescription LocationAlarm1 { get; }

	public static VendorTreeNodeDescription PersonalAlarm1 { get; }

	public static VendorTreeNodeDescription MoneyWorkbenchSpeedup1 { get; }

	public static VendorTreeNodeDescription MoneyWorkbenchSpeedup2 { get; }

	public static VendorTreeNodeDescription MoneyWorkbenchSpeedup3 { get; }

	public static VendorTreeNodeDescription CollectionUpgrade1 { get; }

	public static VendorTreeNodeDescription CollectionUpgrade2 { get; }

	public static VendorTreeNodeDescription CollectionUpgrade3 { get; }

	public static VendorTreeNodeDescription CargoWorkbench1 { get; }

	public static VendorTreeNodeDescription CargoWorkbenchSlot1 { get; }

	public static VendorTreeNodeDescription CargoWorkbenchToolbox1 { get; }

	public static VendorTreeNodeDescription CargoWorkbenchCircularSaw1 { get; }

	public static VendorTreeNodeDescription CargoExchangeWorkbench1 { get; }

	public static VendorTreeNodeDescription CargoExchangeWorkbenchAdditionalSlotUpgrade { get; }

	public static VendorTreeNodeDescription CargoExchangeWorkbenchAdditionalDoubleSlotUpgrade { get; }

	public static VendorTreeNodeDescription CargoExchangeWorkbenchSpeedupUpgrade1 { get; }

	public static VendorTreeNodeDescription CargoExchangeWorkbenchSpeedupUpgrade2 { get; }

	public static VendorTreeNodeDescription FirstAidCabinet1 { get; }

	public static VendorTreeNodeDescription Storage4 { get; }

	public static VendorTreeNodeDescription Storage1 { get; }

	public static VendorTreeNodeDescription Storage2 { get; }

	public static VendorTreeNodeDescription Storage3 { get; }

	public static VendorTreeNodeDescription Storage5 { get; }

	public static VendorTreeNodeDescription Storage6 { get; }

	public static VendorTreeNodeDescription Shelving1 { get; }

	public static VendorTreeNodeDescription Shelving2 { get; }

	public static VendorTreeNodeDescription Shelving3 { get; }

	public static VendorTreeNodeDescription Shelving4 { get; }

	public static VendorTreeNodeDescription Shelving5 { get; }

	public static VendorTreeNodeDescription Shelving6 { get; }

	public static VendorTreeNodeDescription CarLift1 { get; }

	public static VendorTreeNodeDescription CarGarage1 { get; }

	public static VendorTreeNodeDescription CarGarage2 { get; }

	public static VendorTreeNodeDescription HelicopterGarage1 { get; }

	public static VendorTreeNodeDescription WorkshopBuilding1 { get; }

	public static VendorTreeNodeDescription StorageBuilding1 { get; }

	public static VendorTreeNodeDescription CargoManifest2Cumulative { get; }

	public static VendorTreeNodeDescription NarcoFarm1 { get; }

	public static VendorTreeNodeDescription CargoChargeWorkbenchGardenBed { get; }

	public static VendorTreeNodeDescription Fan1 { get; }

	public static VendorTreeNodeDescription WaterPump2 { get; }

	public static VendorTreeNodeDescription UvLamp3 { get; }

	public static VendorTreeNodeDescription MethLab1 { get; }

	public static VendorTreeNodeDescription CargoWorkbenchLabTable1 { get; }

	public static VendorTreeNodeDescription CargoOpenWorkbenchUpgradeAdditionalSlot2 { get; }

	public static VendorTreeNodeDescription CargoProductionWorkbench1 { get; }

	public static VendorTreeNodeDescription CargoProductionWorkbench2 { get; }

	public static VendorTreeNodeDescription CargoProductionWorkbench3 { get; }

	public static VendorTreeNodeDescription CargoProductionWorkbenchUpgradeEngine1 { get; }

	public static VendorTreeNodeDescription CargoProductionWorkbenchUpgradeThermometer1 { get; }

	public static VendorTreeNodeDescription CargoProductionWorkbenchUpgradeConverter1 { get; }

	public static VendorTreeNodeDescription CargoChargeWorkbenchLabFreezer1 { get; }

	public static VendorTreeNodeDescription CargoChargeWorkbenchLabFreezer2 { get; }

	public static VendorTreeNodeDescription CargoChargeWorkbenchLabFreezer3 { get; }

	public static VendorTreeNodeDescription CargoChargeWorkbenchUpgradeEvaporator1 { get; }

	public static VendorTreeNodeDescription CargoChargeWorkbenchUpgradeRefrigerant1 { get; }

	public static VendorTreeNodeDescription ActionCamera2Cumulative { get; }

	public static VendorTreeNodeDescription ActionCamera3Cumulative { get; }

	public static VendorTreeNodeDescription CollectionTable { get; }

	public static VendorTreeNodeDescription FragGrenade1 { get; }

	public static VendorTreeNodeDescription Cb45M1 { get; }

	public static VendorTreeNodeDescription Cb45M2 { get; }

	public static VendorTreeNodeDescription Cb45M3 { get; }

	public static VendorTreeNodeDescription StarhM1 { get; }

	public static VendorTreeNodeDescription StarhM2 { get; }

	public static VendorTreeNodeDescription StarhM3 { get; }

	public static VendorTreeNodeDescription Drm14M1 { get; }

	public static VendorTreeNodeDescription Drm14M2 { get; }

	public static VendorTreeNodeDescription Drm14M3 { get; }

	public static VendorTreeNodeDescription PoliceRadio1 { get; }

	public static VendorTreeNodeDescription PoliceBadge1 { get; }

	public static VendorTreeNodeDescription PoliceBadge2 { get; }

	public static VendorTreeNodeDescription PoliceBadge3 { get; }

	private static VendorTreeNodeDescription New(string id, InventoryItemDescription item)
	{
		return null;
	}
}
