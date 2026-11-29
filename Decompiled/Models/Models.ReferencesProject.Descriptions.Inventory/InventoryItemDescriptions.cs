using Framework.Replication.Enum;
using Models.References;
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
using Models.References.Inventory;
using Models.References.MoneyWorkbench;
using Models.References.Roulette;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.Weapon;

namespace Models.ReferencesProject.Descriptions.Inventory;

public static class InventoryItemDescriptions
{
	private static readonly Enum<InventoryItemDescription> _enum;

	public static ReadOnlyEnum<InventoryItemDescription> Enum => null;

	public static InventoryItemDescription Jp7M1 { get; }

	public static InventoryItemDescription Jp7M2 { get; }

	public static InventoryItemDescription Jp7M3 { get; }

	public static InventoryItemDescription Backpack2 { get; }

	public static InventoryItemDescription Backpack3 { get; }

	public static InventoryItemDescription Backpack4 { get; }

	public static InventoryItemDescription Vest1M1 { get; }

	public static InventoryItemDescription Belt1 { get; }

	public static InventoryItemDescription Belt2 { get; }

	public static InventoryItemDescription Belt3 { get; }

	public static InventoryItemDescription Belt4 { get; }

	public static InventoryItemDescription Injector1 { get; }

	public static InventoryItemDescription Injector2 { get; }

	public static InventoryItemDescription RifleAmmo1 { get; }

	public static InventoryItemDescription MpAmmo1 { get; }

	public static InventoryItemDescription ShotgunAmmo1 { get; }

	public static InventoryItemDescription Vest2M1 { get; }

	public static InventoryItemDescription ArmorPlate1 { get; }

	public static InventoryItemDescription ArmorPlate2 { get; }

	public static InventoryItemDescription Cash1 { get; }

	public static InventoryItemDescription Dp9M1 { get; }

	public static InventoryItemDescription Dp9M2 { get; }

	public static InventoryItemDescription PistolAmmo1 { get; }

	public static InventoryItemDescription Kl545M1 { get; }

	public static InventoryItemDescription Kl545M2 { get; }

	public static InventoryItemDescription Kl545M3 { get; }

	public static InventoryItemDescription LmgM2 { get; }

	public static InventoryItemDescription Cb45M1 { get; }

	public static InventoryItemDescription Cb45M2 { get; }

	public static InventoryItemDescription Cb45M3 { get; }

	public static InventoryItemDescription PoliceRadio1 { get; }

	public static InventoryItemDescription Lockpick1 { get; }

	public static InventoryItemDescription Vest3M1 { get; }

	public static InventoryItemDescription Phone1 { get; }

	public static InventoryItemDescription Phone2 { get; }

	public static InventoryItemDescription Phone3 { get; }

	public static InventoryItemDescription Phone4 { get; }

	public static InventoryItemDescription Phone5 { get; }

	public static InventoryItemDescription Earrings1 { get; }

	public static InventoryItemDescription Earrings2 { get; }

	public static InventoryItemDescription Earrings3 { get; }

	public static InventoryItemDescription Earrings4 { get; }

	public static InventoryItemDescription Earrings5 { get; }

	public static InventoryItemDescription Earrings6 { get; }

	public static InventoryItemDescription Watch1 { get; }

	public static InventoryItemDescription Watch2 { get; }

	public static InventoryItemDescription Watch3 { get; }

	public static InventoryItemDescription Watch4 { get; }

	public static InventoryItemDescription Watch5 { get; }

	public static InventoryItemDescription Watch6 { get; }

	public static InventoryItemDescription Ring1 { get; }

	public static InventoryItemDescription Ring2 { get; }

	public static InventoryItemDescription Ring3 { get; }

	public static InventoryItemDescription Ring4 { get; }

	public static InventoryItemDescription Ring5 { get; }

	public static InventoryItemDescription Ring6 { get; }

	public static InventoryItemDescription Ring7 { get; }

	public static InventoryItemDescription Harris500M1 { get; }

	public static InventoryItemDescription Harris500M2 { get; }

	public static InventoryItemDescription Harris500M3 { get; }

	public static InventoryItemDescription Necklace1 { get; }

	public static InventoryItemDescription Necklace2 { get; }

	public static InventoryItemDescription Necklace3 { get; }

	public static InventoryItemDescription Necklace4 { get; }

	public static InventoryItemDescription Necklace5 { get; }

	public static InventoryItemDescription Necklace6 { get; }

	public static InventoryItemDescription Laptop1 { get; }

	public static InventoryItemDescription Laptop2 { get; }

	public static InventoryItemDescription Laptop3 { get; }

	public static InventoryItemDescription Laptop4 { get; }

	public static InventoryItemDescription Laptop5 { get; }

	public static InventoryItemDescription Laptop6 { get; }

	public static InventoryItemDescription Console1 { get; }

	public static InventoryItemDescription Console2 { get; }

	public static InventoryItemDescription Console3 { get; }

	public static InventoryItemDescription Console4 { get; }

	public static InventoryItemDescription Console5 { get; }

	public static InventoryItemDescription Alcohol1 { get; }

	public static InventoryItemDescription Alcohol2 { get; }

	public static InventoryItemDescription Alcohol3 { get; }

	public static InventoryItemDescription Alcohol4 { get; }

	public static InventoryItemDescription Alcohol5 { get; }

	public static InventoryItemDescription Alcohol6 { get; }

	public static InventoryItemDescription Alcohol7 { get; }

	public static InventoryItemDescription Alcohol8 { get; }

	public static InventoryItemDescription Alcohol9 { get; }

	public static InventoryItemDescription Alcohol10 { get; }

	public static InventoryItemDescription Alcohol11 { get; }

	public static InventoryItemDescription Alcohol12 { get; }

	public static InventoryItemDescription Alcohol13 { get; }

	public static InventoryItemDescription Alcohol14 { get; }

	public static InventoryItemDescription Alcohol15 { get; }

	public static InventoryItemDescription Toaster1 { get; }

	public static InventoryItemDescription Comics1 { get; }

	public static InventoryItemDescription Comics2 { get; }

	public static InventoryItemDescription Comics3 { get; }

	public static InventoryItemDescription Comics4 { get; }

	public static InventoryItemDescription Comics5 { get; }

	public static InventoryItemDescription Journal1 { get; }

	public static InventoryItemDescription Journal2 { get; }

	public static InventoryItemDescription Journal3 { get; }

	public static InventoryItemDescription Journal4 { get; }

	public static InventoryItemDescription Journal5 { get; }

	public static InventoryItemDescription Hairdryer1 { get; }

	public static InventoryItemDescription GraphicsCard1 { get; }

	public static InventoryItemDescription GraphicsCard2 { get; }

	public static InventoryItemDescription Headphones1 { get; }

	public static InventoryItemDescription Headphones2 { get; }

	public static InventoryItemDescription Headphones3 { get; }

	public static InventoryItemDescription Headphones4 { get; }

	public static InventoryItemDescription Headphones5 { get; }

	public static InventoryItemDescription SafeKey1 { get; }

	public static InventoryItemDescription SafeKey2 { get; }

	public static InventoryItemDescription SafeKey3 { get; }

	public static InventoryItemDescription SafeKey4 { get; }

	public static InventoryItemDescription SafeKey5 { get; }

	public static InventoryItemDescription SafeKey6 { get; }

	public static InventoryItemDescription SafeKey7 { get; }

	public static InventoryItemDescription SafeKey8 { get; }

	public static InventoryItemDescription SafeKey9 { get; }

	public static InventoryItemDescription SafeKey10 { get; }

	public static InventoryItemDescription SafeKey11 { get; }

	public static InventoryItemDescription SafeKey12 { get; }

	public static InventoryItemDescription SafeKey13 { get; }

	public static InventoryItemDescription SafeKey14 { get; }

	public static InventoryItemDescription RoomKey1 { get; }

	public static InventoryItemDescription RoomKey2 { get; }

	public static InventoryItemDescription RoomKey3 { get; }

	public static InventoryItemDescription RoomKey4 { get; }

	public static InventoryItemDescription RoomKey5 { get; }

	public static InventoryItemDescription RoomKey6 { get; }

	public static InventoryItemDescription RoomKey7 { get; }

	public static InventoryItemDescription RoomKey8 { get; }

	public static InventoryItemDescription RoomKey9 { get; }

	public static InventoryItemDescription RoomKey10 { get; }

	public static InventoryItemDescription RoomKey11 { get; }

	public static InventoryItemDescription RoomKey12 { get; }

	public static InventoryItemDescription RoomKey13 { get; }

	public static InventoryItemDescription VipKey1 { get; }

	public static InventoryItemDescription VipKey2 { get; }

	public static InventoryItemDescription VipKey3 { get; }

	public static InventoryItemDescription VipKey4 { get; }

	public static InventoryItemDescription VipKey5 { get; }

	public static InventoryItemDescription VipKey6 { get; }

	public static InventoryItemDescription Camera1 { get; }

	public static InventoryItemDescription Camera2 { get; }

	public static InventoryItemDescription Camera3 { get; }

	public static InventoryItemDescription PharmaTools1 { get; }

	public static InventoryItemDescription PharmaTools2 { get; }

	public static InventoryItemDescription PharmaTools3 { get; }

	public static InventoryItemDescription PharmaTools4 { get; }

	public static InventoryItemDescription PharmaTools5 { get; }

	public static InventoryItemDescription PharmaTools6 { get; }

	public static InventoryItemDescription JewelryPouch1 { get; }

	public static InventoryItemDescription AntiqueSet1 { get; }

	public static InventoryItemDescription PictureFake1 { get; }

	public static InventoryItemDescription PictureTube1 { get; }

	public static InventoryItemDescription PictureTube2 { get; }

	public static InventoryItemDescription PictureTube3 { get; }

	public static InventoryItemDescription ElectronicsBox1 { get; }

	public static InventoryItemDescription AlcoholBox1 { get; }

	public static InventoryItemDescription CarSpareParts1 { get; }

	public static InventoryItemDescription PharmaPack1 { get; }

	public static InventoryItemDescription EquipCarbine1 { get; }

	public static InventoryItemDescription EquipCarbine2 { get; }

	public static InventoryItemDescription EquipCarbine3 { get; }

	public static InventoryItemDescription EquipCarbine4 { get; }

	public static InventoryItemDescription WeaponpartsBox1 { get; }

	public static InventoryItemDescription Gunpowder1 { get; }

	public static InventoryItemDescription Gunpowder2 { get; }

	public static InventoryItemDescription Gunpowder3 { get; }

	public static InventoryItemDescription WeaponTrinket1 { get; }

	public static InventoryItemDescription WeaponTrinket2 { get; }

	public static InventoryItemDescription WeaponTrinket3 { get; }

	public static InventoryItemDescription WeaponTrinket4 { get; }

	public static InventoryItemDescription WeaponTrinket5 { get; }

	public static InventoryItemDescription WeaponTrinket6 { get; }

	public static InventoryItemDescription WeaponTrinket7 { get; }

	public static InventoryItemDescription Rc556M1 { get; }

	public static InventoryItemDescription Rc556M2 { get; }

	public static InventoryItemDescription Rc556M3 { get; }

	public static InventoryItemDescription StarhM1 { get; }

	public static InventoryItemDescription StarhM2 { get; }

	public static InventoryItemDescription StarhM3 { get; }

	public static InventoryItemDescription SrreaperM1 { get; }

	public static InventoryItemDescription SrreaperM2 { get; }

	public static InventoryItemDescription SrreaperM3 { get; }

	public static InventoryItemDescription ApscalarM1 { get; }

	public static InventoryItemDescription ApscalarM2 { get; }

	public static InventoryItemDescription ApscalarM3 { get; }

	public static InventoryItemDescription Pdw90M1 { get; }

	public static InventoryItemDescription Pdw90M2 { get; }

	public static InventoryItemDescription Pdw90M3 { get; }

	public static InventoryItemDescription Ordr12M1 { get; }

	public static InventoryItemDescription Ordr12M2 { get; }

	public static InventoryItemDescription Ordr12M3 { get; }

	public static InventoryItemDescription Lbr44M1 { get; }

	public static InventoryItemDescription Lbr44M2 { get; }

	public static InventoryItemDescription GoldBar1 { get; }

	public static InventoryItemDescription Gemstone1 { get; }

	public static InventoryItemDescription Gemstone2 { get; }

	public static InventoryItemDescription Gemstone3 { get; }

	public static InventoryItemDescription Gemstone4 { get; }

	public static InventoryItemDescription Gemstone5 { get; }

	public static InventoryItemDescription Perfume1 { get; }

	public static InventoryItemDescription Perfume2 { get; }

	public static InventoryItemDescription Perfume3 { get; }

	public static InventoryItemDescription Perfume4 { get; }

	public static InventoryItemDescription Perfume5 { get; }

	public static InventoryItemDescription Vinyl1 { get; }

	public static InventoryItemDescription Vinyl2 { get; }

	public static InventoryItemDescription Condoms1 { get; }

	public static InventoryItemDescription Condoms2 { get; }

	public static InventoryItemDescription Condoms3 { get; }

	public static InventoryItemDescription Condoms4 { get; }

	public static InventoryItemDescription Condoms5 { get; }

	public static InventoryItemDescription BaseballCard1 { get; }

	public static InventoryItemDescription BaseballCard2 { get; }

	public static InventoryItemDescription BaseballCard3 { get; }

	public static InventoryItemDescription BaseballCard4 { get; }

	public static InventoryItemDescription BaseballCard5 { get; }

	public static InventoryItemDescription BaseballCard6 { get; }

	public static InventoryItemDescription PokerCards1 { get; }

	public static InventoryItemDescription PokerCards2 { get; }

	public static InventoryItemDescription PokerCards3 { get; }

	public static InventoryItemDescription PokerCards4 { get; }

	public static InventoryItemDescription PokerCards5 { get; }

	public static InventoryItemDescription Drugs1 { get; }

	public static InventoryItemDescription Drugs2 { get; }

	public static InventoryItemDescription Drugs3 { get; }

	public static InventoryItemDescription Drugs4 { get; }

	public static InventoryItemDescription Drugs5 { get; }

	public static InventoryItemDescription DrugsBricket1 { get; }

	public static InventoryItemDescription Drugs6 { get; }

	public static InventoryItemDescription Drill1 { get; }

	public static InventoryItemDescription MiniDrill1 { get; }

	public static InventoryItemDescription Antique1 { get; }

	public static InventoryItemDescription Antique2 { get; }

	public static InventoryItemDescription Antique3 { get; }

	public static InventoryItemDescription Antique4 { get; }

	public static InventoryItemDescription Antique5 { get; }

	public static InventoryItemDescription Antique6 { get; }

	public static InventoryItemDescription Toy1 { get; }

	public static InventoryItemDescription Toy2 { get; }

	public static InventoryItemDescription Toy3 { get; }

	public static InventoryItemDescription Toy4 { get; }

	public static InventoryItemDescription Toy5 { get; }

	public static InventoryItemDescription Lighter1 { get; }

	public static InventoryItemDescription Lighter2 { get; }

	public static InventoryItemDescription Lighter3 { get; }

	public static InventoryItemDescription Lighter4 { get; }

	public static InventoryItemDescription Lighter5 { get; }

	public static InventoryItemDescription Cigar1 { get; }

	public static InventoryItemDescription Cigar2 { get; }

	public static InventoryItemDescription Cigar3 { get; }

	public static InventoryItemDescription Vial1 { get; }

	public static InventoryItemDescription Vial2 { get; }

	public static InventoryItemDescription Vial3 { get; }

	public static InventoryItemDescription Vial4 { get; }

	public static InventoryItemDescription Vial5 { get; }

	public static InventoryItemDescription Vial6 { get; }

	public static InventoryItemDescription Vial7 { get; }

	public static InventoryItemDescription Vest4M1 { get; }

	public static InventoryItemDescription Vest5M1 { get; }

	public static InventoryItemDescription Painkiller1 { get; }

	public static InventoryItemDescription Painkiller2 { get; }

	public static InventoryItemDescription Afak1 { get; }

	public static InventoryItemDescription Equipment1 { get; }

	public static InventoryItemDescription Equipment2 { get; }

	public static InventoryItemDescription Equipment3 { get; }

	public static InventoryItemDescription Equipment4 { get; }

	public static InventoryItemDescription Equipment5 { get; }

	public static InventoryItemDescription Equipment6 { get; }

	public static InventoryItemDescription Equipment7 { get; }

	public static InventoryItemDescription Equipment8 { get; }

	public static InventoryItemDescription Equipment9 { get; }

	public static InventoryItemDescription Equipment10 { get; }

	public static InventoryItemDescription Equipment11 { get; }

	public static InventoryItemDescription Equipment12 { get; }

	public static InventoryItemDescription Burner1 { get; }

	public static InventoryItemDescription Burner2 { get; }

	public static InventoryItemDescription Burner3 { get; }

	public static InventoryItemDescription WeaponCleaning1 { get; }

	public static InventoryItemDescription WeaponCleaning2 { get; }

	public static InventoryItemDescription WeaponCleaning3 { get; }

	public static InventoryItemDescription GunGrease1 { get; }

	public static InventoryItemDescription GunGrease2 { get; }

	public static InventoryItemDescription GunGrease3 { get; }

	public static InventoryItemDescription Blade1 { get; }

	public static InventoryItemDescription Blade2 { get; }

	public static InventoryItemDescription Blade3 { get; }

	public static InventoryItemDescription Blade4 { get; }

	public static InventoryItemDescription Blade5 { get; }

	public static InventoryItemDescription Blade6 { get; }

	public static InventoryItemDescription FluffyCuffs1 { get; }

	public static InventoryItemDescription Dildo1 { get; }

	public static InventoryItemDescription CarParts1 { get; }

	public static InventoryItemDescription CarParts2 { get; }

	public static InventoryItemDescription CarParts3 { get; }

	public static InventoryItemDescription CarParts4 { get; }

	public static InventoryItemDescription CarParts5 { get; }

	public static InventoryItemDescription CarParts6 { get; }

	public static InventoryItemDescription CarParts7 { get; }

	public static InventoryItemDescription CarParts8 { get; }

	public static InventoryItemDescription CarTrinket1 { get; }

	public static InventoryItemDescription CarTrinket2 { get; }

	public static InventoryItemDescription CarTrinket3 { get; }

	public static InventoryItemDescription CarTrinket4 { get; }

	public static InventoryItemDescription CarTrinket5 { get; }

	public static InventoryItemDescription CarTrinket6 { get; }

	public static InventoryItemDescription CarDevice1 { get; }

	public static InventoryItemDescription CarDevice2 { get; }

	public static InventoryItemDescription CarDevice3 { get; }

	public static InventoryItemDescription CarDevice4 { get; }

	public static InventoryItemDescription CarDevice5 { get; }

	public static InventoryItemDescription CarDevice6 { get; }

	public static InventoryItemDescription FragGrenade1 { get; }

	public static InventoryItemDescription GasGrenade1 { get; }

	public static InventoryItemDescription SmokeGrenade1 { get; }

	public static InventoryItemDescription FlashGrenade1 { get; }

	public static InventoryItemDescription StorageLockpick1 { get; }

	public static InventoryItemDescription Tag12kM1 { get; }

	public static InventoryItemDescription Tag12kM2 { get; }

	public static InventoryItemDescription Tag12kM3 { get; }

	public static InventoryItemDescription Drm14M1 { get; }

	public static InventoryItemDescription Drm14M2 { get; }

	public static InventoryItemDescription Drm14M3 { get; }

	public static InventoryItemDescription Mc10M1 { get; }

	public static InventoryItemDescription Mc10M2 { get; }

	public static InventoryItemDescription Mc10M3 { get; }

	public static InventoryItemDescription FukurouTensa { get; }

	public static InventoryItemDescription LonghornVan { get; }

	public static InventoryItemDescription RoyalE { get; }

	public static InventoryItemDescription LonghornTitan { get; }

	public static InventoryItemDescription RoyalJ { get; }

	public static InventoryItemDescription LonghornWild { get; }

	public static InventoryItemDescription BulettiSoltempra { get; }

	public static InventoryItemDescription RomanovR8 { get; }

	public static InventoryItemDescription Home1 { get; }

	public static InventoryItemDescription Home2 { get; }

	public static InventoryItemDescription Home3 { get; }

	public static InventoryItemDescription Wall1 { get; }

	public static InventoryItemDescription Wall2 { get; }

	public static InventoryItemDescription Wall3 { get; }

	public static InventoryItemDescription Wall4 { get; }

	public static InventoryItemDescription CarGarage1 { get; }

	public static InventoryItemDescription CarGarage2 { get; }

	public static InventoryItemDescription HelicopterGarage1 { get; }

	public static InventoryItemDescription CryptoFarm1 { get; }

	public static InventoryItemDescription NarcoFarm1 { get; }

	public static InventoryItemDescription MethLab1 { get; }

	public static InventoryItemDescription StorageBuilding1 { get; }

	public static InventoryItemDescription WorkshopBuilding1 { get; }

	public static InventoryItemDescription CarLift1 { get; }

	public static InventoryItemDescription CargoWorkbench1 { get; }

	public static InventoryItemDescription CargoWorkbenchLabTable1 { get; }

	public static InventoryItemDescription CargoExchangeWorkbench1 { get; }

	public static InventoryItemDescription Storage1 { get; }

	public static InventoryItemDescription Storage2 { get; }

	public static InventoryItemDescription Storage3 { get; }

	public static InventoryItemDescription Storage4 { get; }

	public static InventoryItemDescription Storage5 { get; }

	public static InventoryItemDescription Storage6 { get; }

	public static InventoryItemDescription Shelving1 { get; }

	public static InventoryItemDescription Shelving2 { get; }

	public static InventoryItemDescription Shelving3 { get; }

	public static InventoryItemDescription Shelving4 { get; }

	public static InventoryItemDescription Shelving5 { get; }

	public static InventoryItemDescription Shelving6 { get; }

	public static InventoryItemDescription CargoWorkbenchSlot1 { get; }

	public static InventoryItemDescription CargoWorkbenchToolbox1 { get; }

	public static InventoryItemDescription CargoWorkbenchPlasmaCutter1 { get; }

	public static InventoryItemDescription CargoWorkbenchCircularSaw1 { get; }

	public static InventoryItemDescription CargoExchangeWorkbenchSpeedupUpgrade1 { get; }

	public static InventoryItemDescription CargoExchangeWorkbenchSpeedupUpgrade2 { get; }

	public static InventoryItemDescription CargoExchangeWorkbenchAdditionalSlotUpgrade { get; }

	public static InventoryItemDescription CargoExchangeWorkbenchAdditionalDoubleSlotUpgrade { get; }

	public static InventoryItemDescription CollectionUpgrade1 { get; }

	public static InventoryItemDescription CollectionUpgrade2 { get; }

	public static InventoryItemDescription CollectionUpgrade3 { get; }

	public static InventoryItemDescription MoneyWorkbenchSpeedup1 { get; }

	public static InventoryItemDescription MoneyWorkbenchSpeedup2 { get; }

	public static InventoryItemDescription MoneyWorkbenchSpeedup3 { get; }

	public static InventoryItemDescription Garbage1 { get; }

	public static InventoryItemDescription Garbage2 { get; }

	public static InventoryItemDescription Garbage3 { get; }

	public static InventoryItemDescription Garbage4 { get; }

	public static InventoryItemDescription CarPoliceRadio1 { get; }

	public static InventoryItemDescription CarEcu1 { get; }

	public static InventoryItemDescription CarEcu2 { get; }

	public static InventoryItemDescription CarEcu3 { get; }

	public static InventoryItemDescription CarTurbocharger1 { get; }

	public static InventoryItemDescription CarTurbocharger2 { get; }

	public static InventoryItemDescription CarEngineCooling1 { get; }

	public static InventoryItemDescription CarEngineCooling2 { get; }

	public static InventoryItemDescription CarSuspension1 { get; }

	public static InventoryItemDescription CarSuspension2 { get; }

	public static InventoryItemDescription CarSteeringRack1 { get; }

	public static InventoryItemDescription CarSteeringRack2 { get; }

	public static InventoryItemDescription GrenadeLauncherShell1 { get; }

	public static InventoryItemDescription YachtKey1 { get; }

	public static InventoryItemDescription UvLamp3 { get; }

	public static InventoryItemDescription WaterPump2 { get; }

	public static InventoryItemDescription Fan1 { get; }

	public static InventoryItemDescription CargoChargeWorkbenchUpgradeEvaporator1 { get; }

	public static InventoryItemDescription CargoChargeWorkbenchUpgradeRefrigerant1 { get; }

	public static InventoryItemDescription CargoOpenWorkbenchUpgradeAdditionalSlot2 { get; }

	public static InventoryItemDescription DepositBox1Cumulative { get; }

	public static InventoryItemDescription DepositBox1Full { get; }

	public static InventoryItemDescription Usb1Cumulative { get; }

	public static InventoryItemDescription Usb1Full { get; }

	public static InventoryItemDescription Tablet1Cumulative { get; }

	public static InventoryItemDescription Tablet1Full { get; }

	public static InventoryItemDescription CargoManifest1Cumulative { get; }

	public static InventoryItemDescription CargoManifest1Full { get; }

	public static InventoryItemDescription CargoManifest2Cumulative { get; }

	public static InventoryItemDescription CargoManifest2Full { get; }

	public static InventoryItemDescription CargoManifest3Cumulative { get; }

	public static InventoryItemDescription CargoManifest3Full { get; }

	public static InventoryItemDescription ActionCamera1Cumulative { get; }

	public static InventoryItemDescription ActionCamera1Full { get; }

	public static InventoryItemDescription ActionCamera2Cumulative { get; }

	public static InventoryItemDescription ActionCamera2Full { get; }

	public static InventoryItemDescription ActionCamera3Cumulative { get; }

	public static InventoryItemDescription ActionCamera3Full { get; }

	public static InventoryItemDescription CarInventory1 { get; }

	public static InventoryItemDescription CarInventory2 { get; }

	public static InventoryItemDescription CarInventory3 { get; }

	public static InventoryItemDescription CarCargo1 { get; }

	public static InventoryItemDescription CarCargo2 { get; }

	public static InventoryItemDescription DefenseModule1 { get; }

	public static InventoryItemDescription DefenseModule2 { get; }

	public static InventoryItemDescription DefenseModule3 { get; }

	public static InventoryItemDescription PersonalAlarm1 { get; }

	public static InventoryItemDescription LocationAlarm1 { get; }

	public static InventoryItemDescription ClanAlarm1 { get; }

	public static InventoryItemDescription EggFaberge1 { get; }

	public static InventoryItemDescription AutoFlipper1 { get; }

	public static InventoryItemDescription Decoder1 { get; }

	public static InventoryItemDescription Decoder2 { get; }

	public static InventoryItemDescription Decoder3 { get; }

	public static InventoryItemDescription FirstAidCabinet1 { get; }

	public static InventoryItemDescription SettlementSale1 { get; }

	public static InventoryItemDescription SettlementSale2 { get; }

	public static InventoryItemDescription SettlementSale3 { get; }

	public static InventoryItemDescription PlotSale1 { get; }

	public static InventoryItemDescription PlotSale2 { get; }

	public static InventoryItemDescription PlotSale3 { get; }

	public static InventoryItemDescription PoliceBadge1 { get; }

	public static InventoryItemDescription PoliceBadge2 { get; }

	public static InventoryItemDescription PoliceBadge3 { get; }

	public static InventoryItemDescription CryptoWorkbench1 { get; }

	public static InventoryItemDescription VideoCard1 { get; }

	public static InventoryItemDescription BrokenVideoCard { get; }

	public static InventoryItemDescription CryptoWallet { get; }

	public static InventoryItemDescription CryptoWorkbenchSpeedupUpgrade { get; }

	public static InventoryItemDescription CryptoWorkbenchCoolingUpgrade { get; }

	public static InventoryItemDescription CargoProductionWorkbench1 { get; }

	public static InventoryItemDescription CargoProductionWorkbench2 { get; }

	public static InventoryItemDescription CargoProductionWorkbench3 { get; }

	public static InventoryItemDescription CargoProductionWorkbenchUpgradeEngine1 { get; }

	public static InventoryItemDescription CargoProductionWorkbenchUpgradeThermometer1 { get; }

	public static InventoryItemDescription CargoProductionWorkbenchUpgradeConverter1 { get; }

	public static InventoryItemDescription Vulture50M1 { get; }

	public static InventoryItemDescription Vulture50M2 { get; }

	public static InventoryItemDescription PoliceEvidence1 { get; }

	public static InventoryItemDescription GlassCutter1 { get; }

	public static InventoryItemDescription CargoChargeWorkbenchGardenBed { get; }

	public static InventoryItemDescription CargoChargeWorkbenchLabFreezer1 { get; }

	public static InventoryItemDescription CargoChargeWorkbenchLabFreezer2 { get; }

	public static InventoryItemDescription CargoChargeWorkbenchLabFreezer3 { get; }

	public static InventoryItemDescription LotteryTicket1 { get; }

	public static InventoryItemDescription LotteryTicketLow1 { get; }

	public static InventoryItemDescription LotteryTicketMedium1 { get; }

	public static InventoryItemDescription LotteryTicketHigh1 { get; }

	public static InventoryItemDescription LotteryTicketJackpot1 { get; }

	public static InventoryItemDescription Wallet1 { get; }

	public static InventoryItemDescription Figurine1 { get; }

	public static InventoryItemDescription Package1 { get; }

	public static InventoryItemDescription Cube1 { get; }

	public static InventoryItemDescription Cube2 { get; }

	public static InventoryItemDescription Cube3 { get; }

	public static InventoryItemDescription Cube4 { get; }

	public static InventoryItemDescription Cube5 { get; }

	public static InventoryItemDescription BushDrugs1 { get; }

	public static InventoryItemDescription BushDrugs2 { get; }

	public static InventoryItemDescription BushDrugs3 { get; }

	public static InventoryItemDescription LabCrystal1 { get; }

	public static InventoryItemDescription LabCrystal2 { get; }

	public static InventoryItemDescription LabCrystal3 { get; }

	public static InventoryItemDescription RouletteChip1 { get; }

	public static InventoryItemDescription RouletteChip5 { get; }

	public static InventoryItemDescription RouletteChip25 { get; }

	public static InventoryItemDescription RouletteChip50 { get; }

	public static InventoryItemDescription RouletteChip100 { get; }

	public static InventoryItemDescription CollectionTable { get; }

	public static InventoryItemDescription EvictPlot1 { get; }

	public static InventoryItemDescription BoltCutter { get; }

	public static InventoryItemDescription SuperBoltCutter { get; }

	private static InventoryItemDescription New(string id, InventoryItemType type, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, int cellsSizeX, int cellsSizeY, int stackSize, RarityItem rarity, bool isSellAvailable = true, int inventoryLines = 0, int pocketCount = 0, bool isKey = false, int durability = 0, UsableItemDescription usableItem = null, ThrowableItemDescription throwableItem = null, ArmorDescription armor = null, WeaponDescription weapon = null, AmmoDescription ammo = null, CarSlotDescription car = null, HelicopterSlotDescription helicopter = null, MainBuildingDescription mainBuildingDescription = null, CompoundWallDescription compoundWallDescription = null, OutbuildingDescription outbuildingDescription = null, CollectionTableDescription collectionTable = null, CargoOpenWorkbenchDescription cargoOpenWorkbenchDescription = null, CargoExchangeWorkbenchDescription cargoExchangeWorkbenchDescription = null, CargoChargeWorkbenchDescription cargoChargeWorkbenchDescription = null, StorageDescription storageDescription = null, ShelvingDescription shelvingDescription = null, CargoOpenWorkbenchUpgradeDescription cargoOpenWorkbenchUpgradeDescription = null, CargoExchangeWorkbenchUpgradeDescription cargoExchangeWorkbenchUpgradeDescription = null, CollectionTableUpgradeSlotDescription collectionTableUpgradeSlotDescription = null, MoneyWorkbenchUpgradeDescription moneyWorkbenchUpgradeDescription = null, AlarmCarUpgradeDescription alarmCarUpgradeDescription = null, PoliceRadioCarUpgradeDescription policeRadioCarUpgradeDescription = null, HornCarUpgradeDescription hornCarUpgradeDescription = null, EcuCarUpgradeDescription ecuCarUpgradeDescription = null, TurbochargerCarUpgradeDescription turbochargerCarUpgradeDescription = null, EngineCoolingCarUpgradeDescription engineCoolingCarUpgradeDescription = null, NitroCarUpgradeDescription nitroCarUpgradeDescription = null, SuspensionCarUpgradeDescription suspensionCarUpgradeDescription = null, SteeringRackCarUpgradeDescription steeringRackCarUpgradeDescription = null, TrunkInventoryCarUpgradeDescription trunkInventoryCarUpgradeDescription = null, TrunkCargoInventoryCarUpgradeDescription trunkCargoInventoryCarUpgradeDescription = null, CumulativeItemDescription cumulativeItemDescription = null, DefenseBlockDefenseModuleDescription defenseBlockDefenseModuleDescription = null, DefenseBlockSpecialModuleDescription defenseBlockSpecialModuleDescription = null, PlotBuildingDecoderDescription decoderDescription = null, FirstAidCabinetDescription firstAidCabinetDescription = null, BillOfSaleDescription billOfSaleDescription = null, PoliceBadgeDescription policeBadgeDescription = null, CryptoWorkbenchDescription cryptoWorkbenchDescription = null, VideoCardDescription videoCardDescription = null, CryptoWorkbenchEfficiencyUpgradeDescription cryptoWorkbenchEfficiencyUpgradeDescription = null, CryptoWorkbenchSpeedupUpgradeDescription cryptoWorkbenchSpeedupUpgradeDescription = null, CargoProductionWorkbenchDescription cargoProductionWorkbenchDescription = null, CargoProductionWorkbenchResultWeightsUpgradeDescription cargoProductionWorkbenchResultWeightsUpgradeDescription = null, CargoChargeWorkbenchSpeedupUpgradeDescription cargoChargeWorkbenchSpeedupUpgradeDescription = null, RouletteChipDescription rouletteChipDescription = null, BoltCutterDescription boltCutterDescription = null)
	{
		return null;
	}

	private static InventoryItemDescription CreateMainBuilding(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, MainBuildingDescription mainBuildingDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateCompoundWall(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, CompoundWallDescription compoundWallDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateOutbuilding(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, OutbuildingDescription outbuildingDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateCargoOpenWorkbench(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, CargoOpenWorkbenchDescription cargoOpenWorkbenchDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateCargoExchangeWorkbench(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, CargoExchangeWorkbenchDescription cargoExchangeWorkbenchDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateConsumableItem(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier)
	{
		return null;
	}

	private static InventoryItemDescription CreateCargoChargeWorkbench(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, CargoChargeWorkbenchDescription cargoChargeWorkbenchDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateStorage(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, StorageDescription storageDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateShelving(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, ShelvingDescription shelvingDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateCargoOpenWorkbenchUpgrade(string id, int cellsSizeX, int cellsSizeY, int rarity, int stackSize, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, CargoOpenWorkbenchUpgradeDescription cargoOpenWorkbenchUpgradeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateCargoExchangeWorkbenchUpgrade(string id, int cellsSizeX, int cellsSizeY, int rarity, int stackSize, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, CargoExchangeWorkbenchUpgradeDescription cargoExchangeWorkbenchUpgradeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateCollectionTableUpgrade(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, CollectionTableUpgradeSlotDescription collectionTableUpgradeSlotDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateMoneyWorkbenchUpgrade(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, MoneyWorkbenchUpgradeDescription moneyWorkbenchUpgradeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateCashItem(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice)
	{
		return null;
	}

	private static InventoryItemDescription CreateAlarmCarUpgrade(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, AlarmCarUpgradeDescription alarmCarUpgradeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreatePoliceRadioCarUpgrade(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, PoliceRadioCarUpgradeDescription policeRadioCarUpgradeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateHornCarUpgrade(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, HornCarUpgradeDescription hornCarUpgradeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateEcuCarUpgrade(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, EcuCarUpgradeDescription ecuCarUpgradeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateTurbochargerCarUpgrade(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, TurbochargerCarUpgradeDescription turbochargerCarUpgradeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateEngineCoolingCarUpgrade(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, EngineCoolingCarUpgradeDescription engineCoolingCarUpgradeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateNitroCarUpgrade(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, NitroCarUpgradeDescription nitroCarUpgradeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateSuspensionCarUpgrade(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, SuspensionCarUpgradeDescription suspensionCarUpgradeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateSteeringRackCarUpgrade(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, SteeringRackCarUpgradeDescription steeringRackCarUpgradeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateTrunkInventoryCarUpgrade(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, TrunkInventoryCarUpgradeDescription trunkInventoryCarUpgradeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateTrunkCargoInventoryCarUpgrade(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, TrunkCargoInventoryCarUpgradeDescription trunkCargoInventoryCarUpgradeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateSmgWeapon(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, WeaponDescription weapon, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, int durability)
	{
		return null;
	}

	private static InventoryItemDescription CreateBackpack(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, int inventoryLines)
	{
		return null;
	}

	private static InventoryItemDescription CreateArmor(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, ArmorDescription armor, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, int durability)
	{
		return null;
	}

	private static InventoryItemDescription CreateBelt(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, int pocketCount)
	{
		return null;
	}

	private static InventoryItemDescription CreateMedicine(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, UsableItemDescription usableItem)
	{
		return null;
	}

	private static InventoryItemDescription CreateAmmo(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, AmmoDescription ammo)
	{
		return null;
	}

	private static InventoryItemDescription CreateArmorPlate(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, UsableItemDescription usableItem)
	{
		return null;
	}

	private static InventoryItemDescription CreateHandgun(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, WeaponDescription weapon, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, int durability)
	{
		return null;
	}

	private static InventoryItemDescription CreateAssaultRifle(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, WeaponDescription weapon, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, int durability)
	{
		return null;
	}

	private static InventoryItemDescription CreateKeyWarehouse(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, bool isKey)
	{
		return null;
	}

	private static InventoryItemDescription CreateKeyWarehouse(string id, int cellsSizeX, int cellsSizeY, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, int stackSize)
	{
		return null;
	}

	private static InventoryItemDescription CreatePoliceRadio(string id, int cellsSizeX, int cellsSizeY, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, int stackSize)
	{
		return null;
	}

	private static InventoryItemDescription CreateLockpick(string id, int cellsSizeX, int cellsSizeY, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, int stackSize)
	{
		return null;
	}

	private static InventoryItemDescription CreateSell(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier)
	{
		return null;
	}

	private static InventoryItemDescription CreateShotgun(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, WeaponDescription weapon, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, int durability)
	{
		return null;
	}

	private static InventoryItemDescription CreateKeyContainer(string id, int cellsSizeX, int cellsSizeY, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, int stackSize)
	{
		return null;
	}

	private static InventoryItemDescription CreateGrenade(string id, int cellsSizeX, int cellsSizeY, int rarity, int basePrice, ThrowableItemDescription throwableItem, InventoryItemSellPriceModifier sellPriceModifier, int stackSize)
	{
		return null;
	}

	private static InventoryItemDescription CreateCar(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, CarSlotDescription carSlotDescription, InventoryItemSellPriceModifier sellPriceModifier)
	{
		return null;
	}

	private static InventoryItemDescription CreateHelicopter(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, HelicopterSlotDescription helicopterSlotDescription, InventoryItemSellPriceModifier sellPriceModifier)
	{
		return null;
	}

	private static InventoryItemDescription CreateCumulativeItem(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, CumulativeItemDescription cumulativeItemDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateDefenseBlockDefenseModule(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, DefenseBlockDefenseModuleDescription defenseBlockDefenseModuleDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateDefenseBlockSpecialModule(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, DefenseBlockSpecialModuleDescription defenseBlockSpecialModuleDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateDecoder(string id, int cellsSizeX, int cellsSizeY, int stackSize, int basePrice, int rarity, PlotBuildingDecoderDescription decoderDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateFirstAid(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, FirstAidCabinetDescription firstAidCabinetDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateBillOfSale(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, BillOfSaleDescription billOfSaleDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreatePoliceBadge(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, PoliceBadgeDescription policeBadgeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateCryptoWorkbench(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, CryptoWorkbenchDescription cryptoWorkbenchDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateVideoCard(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, VideoCardDescription cardDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateCryptoWorkbenchUpgrade(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, CryptoWorkbenchEfficiencyUpgradeDescription efficiencyUpgradeDescription = null, CryptoWorkbenchSpeedupUpgradeDescription speedupUpgradeDescription = null)
	{
		return null;
	}

	private static InventoryItemDescription CreateCargoProductionWorkbench(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, CargoProductionWorkbenchDescription cargoProductionWorkbenchDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateCargoProductionWorkbenchUpgrade(string id, int cellsSizeX, int cellsSizeY, int rarity, int stackSize, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, CargoProductionWorkbenchResultWeightsUpgradeDescription cargoProductionWorkbenchResultWeightsUpgradeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateCargoChargeWorkbenchSpeedupUpgrade(string id, int cellsSizeX, int cellsSizeY, int rarity, int stackSize, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, CargoChargeWorkbenchSpeedupUpgradeDescription cargoChargeWorkbenchSpeedupUpgradeDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateRouletteChip(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, RouletteChipDescription rouletteChipDescription)
	{
		return null;
	}

	private static InventoryItemDescription CreateCollectionTable(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, CollectionTableDescription collectionTable)
	{
		return null;
	}

	private static InventoryItemDescription CreateBoltCutter(string id, int cellsSizeX, int cellsSizeY, int stackSize, int rarity, int basePrice, InventoryItemSellPriceModifier sellPriceModifier, BoltCutterDescription boltCutterDescription)
	{
		return null;
	}
}
