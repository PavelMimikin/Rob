using System.Runtime.CompilerServices;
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

namespace Models.ReferencesProject.Descriptions.Inventory
{
	public static class InventoryItemDescriptions
	{
		private static readonly Enum<InventoryItemDescription> _enum;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CJp7M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CJp7M2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CJp7M3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBackpack2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBackpack3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBackpack4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVest1M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBelt1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBelt2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBelt3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBelt4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CInjector1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CInjector2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRifleAmmo1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CMpAmmo1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CShotgunAmmo1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVest2M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CArmorPlate1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CArmorPlate2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCash1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDp9M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDp9M2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPistolAmmo1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CKl545M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CKl545M2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CKl545M3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLmgM2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCb45M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCb45M2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCb45M3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPoliceRadio1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLockpick1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVest3M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPhone1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPhone2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPhone3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPhone4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPhone5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEarrings1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEarrings2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEarrings3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEarrings4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEarrings5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEarrings6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWatch1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWatch2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWatch3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWatch4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWatch5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWatch6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRing1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRing2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRing3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRing4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRing5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRing6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRing7_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CHarris500M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CHarris500M2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CHarris500M3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CNecklace1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CNecklace2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CNecklace3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CNecklace4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CNecklace5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CNecklace6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLaptop1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLaptop2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLaptop3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLaptop4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLaptop5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLaptop6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CConsole1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CConsole2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CConsole3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CConsole4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CConsole5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAlcohol1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAlcohol2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAlcohol3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAlcohol4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAlcohol5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAlcohol6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAlcohol7_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAlcohol8_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAlcohol9_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAlcohol10_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAlcohol11_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAlcohol12_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAlcohol13_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAlcohol14_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAlcohol15_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CToaster1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CComics1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CComics2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CComics3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CComics4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CComics5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CJournal1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CJournal2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CJournal3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CJournal4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CJournal5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CHairdryer1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGraphicsCard1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGraphicsCard2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CHeadphones1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CHeadphones2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CHeadphones3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CHeadphones4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CHeadphones5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSafeKey1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSafeKey2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSafeKey3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSafeKey4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSafeKey5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSafeKey6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSafeKey7_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSafeKey8_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSafeKey9_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSafeKey10_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSafeKey11_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSafeKey12_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSafeKey13_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSafeKey14_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRoomKey1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRoomKey2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRoomKey3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRoomKey4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRoomKey5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRoomKey6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRoomKey7_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRoomKey8_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRoomKey9_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRoomKey10_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRoomKey11_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRoomKey12_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRoomKey13_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVipKey1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVipKey2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVipKey3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVipKey4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVipKey5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVipKey6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCamera1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCamera2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCamera3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPharmaTools1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPharmaTools2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPharmaTools3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPharmaTools4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPharmaTools5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPharmaTools6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CJewelryPouch1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAntiqueSet1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPictureFake1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPictureTube1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPictureTube2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPictureTube3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CElectronicsBox1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAlcoholBox1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarSpareParts1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPharmaPack1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEquipCarbine1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEquipCarbine2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEquipCarbine3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEquipCarbine4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWeaponpartsBox1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGunpowder1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGunpowder2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGunpowder3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWeaponTrinket1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWeaponTrinket2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWeaponTrinket3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWeaponTrinket4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWeaponTrinket5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWeaponTrinket6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWeaponTrinket7_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRc556M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRc556M2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRc556M3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CStarhM1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CStarhM2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CStarhM3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSrreaperM1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSrreaperM2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSrreaperM3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CApscalarM1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CApscalarM2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CApscalarM3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPdw90M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPdw90M2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPdw90M3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003COrdr12M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003COrdr12M2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003COrdr12M3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLbr44M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLbr44M2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGoldBar1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGemstone1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGemstone2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGemstone3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGemstone4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGemstone5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPerfume1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPerfume2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPerfume3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPerfume4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPerfume5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVinyl1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVinyl2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCondoms1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCondoms2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCondoms3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCondoms4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCondoms5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBaseballCard1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBaseballCard2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBaseballCard3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBaseballCard4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBaseballCard5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBaseballCard6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPokerCards1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPokerCards2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPokerCards3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPokerCards4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPokerCards5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDrugs1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDrugs2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDrugs3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDrugs4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDrugs5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDrugsBricket1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDrugs6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDrill1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CMiniDrill1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAntique1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAntique2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAntique3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAntique4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAntique5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAntique6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CToy1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CToy2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CToy3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CToy4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CToy5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLighter1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLighter2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLighter3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLighter4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLighter5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCigar1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCigar2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCigar3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVial1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVial2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVial3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVial4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVial5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVial6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVial7_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVest4M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVest5M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPainkiller1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPainkiller2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAfak1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEquipment1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEquipment2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEquipment3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEquipment4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEquipment5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEquipment6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEquipment7_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEquipment8_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEquipment9_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEquipment10_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEquipment11_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEquipment12_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBurner1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBurner2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBurner3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWeaponCleaning1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWeaponCleaning2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWeaponCleaning3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGunGrease1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGunGrease2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGunGrease3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBlade1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBlade2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBlade3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBlade4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBlade5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBlade6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CFluffyCuffs1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDildo1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarParts1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarParts2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarParts3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarParts4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarParts5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarParts6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarParts7_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarParts8_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarTrinket1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarTrinket2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarTrinket3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarTrinket4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarTrinket5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarTrinket6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarDevice1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarDevice2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarDevice3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarDevice4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarDevice5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarDevice6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CFragGrenade1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGasGrenade1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSmokeGrenade1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CFlashGrenade1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CStorageLockpick1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CTag12kM1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CTag12kM2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CTag12kM3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDrm14M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDrm14M2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDrm14M3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CMc10M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CMc10M2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CMc10M3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CFukurouTensa_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLonghornVan_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRoyalE_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLonghornTitan_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRoyalJ_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLonghornWild_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBulettiSoltempra_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRomanovR8_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CHome1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CHome2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CHome3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWall1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWall2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWall3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWall4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarGarage1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarGarage2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CHelicopterGarage1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCryptoFarm1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CNarcoFarm1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CMethLab1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CStorageBuilding1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWorkshopBuilding1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarLift1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoWorkbench1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoWorkbenchLabTable1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoExchangeWorkbench1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CStorage1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CStorage2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CStorage3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CStorage4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CStorage5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CStorage6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CShelving1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CShelving2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CShelving3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CShelving4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CShelving5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CShelving6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoWorkbenchSlot1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoWorkbenchToolbox1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoWorkbenchPlasmaCutter1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoWorkbenchCircularSaw1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoExchangeWorkbenchSpeedupUpgrade1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoExchangeWorkbenchSpeedupUpgrade2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoExchangeWorkbenchAdditionalSlotUpgrade_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoExchangeWorkbenchAdditionalDoubleSlotUpgrade_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCollectionUpgrade1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCollectionUpgrade2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCollectionUpgrade3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CMoneyWorkbenchSpeedup1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CMoneyWorkbenchSpeedup2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CMoneyWorkbenchSpeedup3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGarbage1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGarbage2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGarbage3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGarbage4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarPoliceRadio1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarEcu1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarEcu2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarEcu3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarTurbocharger1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarTurbocharger2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarEngineCooling1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarEngineCooling2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarSuspension1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarSuspension2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarSteeringRack1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarSteeringRack2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGrenadeLauncherShell1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CYachtKey1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CUvLamp3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWaterPump2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CFan1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoChargeWorkbenchUpgradeEvaporator1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoChargeWorkbenchUpgradeRefrigerant1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoOpenWorkbenchUpgradeAdditionalSlot2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDepositBox1Cumulative_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDepositBox1Full_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CUsb1Cumulative_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CUsb1Full_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CTablet1Cumulative_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CTablet1Full_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoManifest1Cumulative_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoManifest1Full_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoManifest2Cumulative_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoManifest2Full_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoManifest3Cumulative_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoManifest3Full_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CActionCamera1Cumulative_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CActionCamera1Full_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CActionCamera2Cumulative_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CActionCamera2Full_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CActionCamera3Cumulative_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CActionCamera3Full_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarInventory1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarInventory2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarInventory3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarCargo1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCarCargo2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDefenseModule1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDefenseModule2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDefenseModule3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPersonalAlarm1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLocationAlarm1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CClanAlarm1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEggFaberge1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CAutoFlipper1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDecoder1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDecoder2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CDecoder3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CFirstAidCabinet1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSettlementSale1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSettlementSale2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSettlementSale3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPlotSale1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPlotSale2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPlotSale3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPoliceBadge1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPoliceBadge2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPoliceBadge3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCryptoWorkbench1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVideoCard1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBrokenVideoCard_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCryptoWallet_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCryptoWorkbenchSpeedupUpgrade_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCryptoWorkbenchCoolingUpgrade_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoProductionWorkbench1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoProductionWorkbench2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoProductionWorkbench3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoProductionWorkbenchUpgradeEngine1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoProductionWorkbenchUpgradeThermometer1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoProductionWorkbenchUpgradeConverter1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVulture50M1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CVulture50M2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPoliceEvidence1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CGlassCutter1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoChargeWorkbenchGardenBed_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoChargeWorkbenchLabFreezer1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoChargeWorkbenchLabFreezer2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCargoChargeWorkbenchLabFreezer3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLotteryTicket1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLotteryTicketLow1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLotteryTicketMedium1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLotteryTicketHigh1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLotteryTicketJackpot1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CWallet1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CFigurine1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CPackage1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCube1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCube2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCube3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCube4_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCube5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBushDrugs1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBushDrugs2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBushDrugs3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLabCrystal1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLabCrystal2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CLabCrystal3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRouletteChip1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRouletteChip5_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRouletteChip25_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRouletteChip50_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CRouletteChip100_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CCollectionTable_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CEvictPlot1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CBoltCutter_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemDescription _003CSuperBoltCutter_003Ek__BackingField;

		public static ReadOnlyEnum<InventoryItemDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static InventoryItemDescription Jp7M1
		{
			[CompilerGenerated]
			get
			{
				return _003CJp7M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Jp7M2
		{
			[CompilerGenerated]
			get
			{
				return _003CJp7M2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Jp7M3
		{
			[CompilerGenerated]
			get
			{
				return _003CJp7M3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Backpack2
		{
			[CompilerGenerated]
			get
			{
				return _003CBackpack2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Backpack3
		{
			[CompilerGenerated]
			get
			{
				return _003CBackpack3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Backpack4
		{
			[CompilerGenerated]
			get
			{
				return _003CBackpack4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Vest1M1
		{
			[CompilerGenerated]
			get
			{
				return _003CVest1M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Belt1
		{
			[CompilerGenerated]
			get
			{
				return _003CBelt1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Belt2
		{
			[CompilerGenerated]
			get
			{
				return _003CBelt2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Belt3
		{
			[CompilerGenerated]
			get
			{
				return _003CBelt3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Belt4
		{
			[CompilerGenerated]
			get
			{
				return _003CBelt4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Injector1
		{
			[CompilerGenerated]
			get
			{
				return _003CInjector1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Injector2
		{
			[CompilerGenerated]
			get
			{
				return _003CInjector2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RifleAmmo1
		{
			[CompilerGenerated]
			get
			{
				return _003CRifleAmmo1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription MpAmmo1
		{
			[CompilerGenerated]
			get
			{
				return _003CMpAmmo1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription ShotgunAmmo1
		{
			[CompilerGenerated]
			get
			{
				return _003CShotgunAmmo1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Vest2M1
		{
			[CompilerGenerated]
			get
			{
				return _003CVest2M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription ArmorPlate1
		{
			[CompilerGenerated]
			get
			{
				return _003CArmorPlate1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription ArmorPlate2
		{
			[CompilerGenerated]
			get
			{
				return _003CArmorPlate2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Cash1
		{
			[CompilerGenerated]
			get
			{
				return _003CCash1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Dp9M1
		{
			[CompilerGenerated]
			get
			{
				return _003CDp9M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Dp9M2
		{
			[CompilerGenerated]
			get
			{
				return _003CDp9M2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PistolAmmo1
		{
			[CompilerGenerated]
			get
			{
				return _003CPistolAmmo1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Kl545M1
		{
			[CompilerGenerated]
			get
			{
				return _003CKl545M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Kl545M2
		{
			[CompilerGenerated]
			get
			{
				return _003CKl545M2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Kl545M3
		{
			[CompilerGenerated]
			get
			{
				return _003CKl545M3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription LmgM2
		{
			[CompilerGenerated]
			get
			{
				return _003CLmgM2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Cb45M1
		{
			[CompilerGenerated]
			get
			{
				return _003CCb45M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Cb45M2
		{
			[CompilerGenerated]
			get
			{
				return _003CCb45M2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Cb45M3
		{
			[CompilerGenerated]
			get
			{
				return _003CCb45M3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PoliceRadio1
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceRadio1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Lockpick1
		{
			[CompilerGenerated]
			get
			{
				return _003CLockpick1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Vest3M1
		{
			[CompilerGenerated]
			get
			{
				return _003CVest3M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Phone1
		{
			[CompilerGenerated]
			get
			{
				return _003CPhone1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Phone2
		{
			[CompilerGenerated]
			get
			{
				return _003CPhone2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Phone3
		{
			[CompilerGenerated]
			get
			{
				return _003CPhone3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Phone4
		{
			[CompilerGenerated]
			get
			{
				return _003CPhone4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Phone5
		{
			[CompilerGenerated]
			get
			{
				return _003CPhone5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Earrings1
		{
			[CompilerGenerated]
			get
			{
				return _003CEarrings1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Earrings2
		{
			[CompilerGenerated]
			get
			{
				return _003CEarrings2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Earrings3
		{
			[CompilerGenerated]
			get
			{
				return _003CEarrings3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Earrings4
		{
			[CompilerGenerated]
			get
			{
				return _003CEarrings4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Earrings5
		{
			[CompilerGenerated]
			get
			{
				return _003CEarrings5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Earrings6
		{
			[CompilerGenerated]
			get
			{
				return _003CEarrings6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Watch1
		{
			[CompilerGenerated]
			get
			{
				return _003CWatch1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Watch2
		{
			[CompilerGenerated]
			get
			{
				return _003CWatch2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Watch3
		{
			[CompilerGenerated]
			get
			{
				return _003CWatch3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Watch4
		{
			[CompilerGenerated]
			get
			{
				return _003CWatch4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Watch5
		{
			[CompilerGenerated]
			get
			{
				return _003CWatch5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Watch6
		{
			[CompilerGenerated]
			get
			{
				return _003CWatch6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Ring1
		{
			[CompilerGenerated]
			get
			{
				return _003CRing1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Ring2
		{
			[CompilerGenerated]
			get
			{
				return _003CRing2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Ring3
		{
			[CompilerGenerated]
			get
			{
				return _003CRing3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Ring4
		{
			[CompilerGenerated]
			get
			{
				return _003CRing4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Ring5
		{
			[CompilerGenerated]
			get
			{
				return _003CRing5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Ring6
		{
			[CompilerGenerated]
			get
			{
				return _003CRing6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Ring7
		{
			[CompilerGenerated]
			get
			{
				return _003CRing7_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Harris500M1
		{
			[CompilerGenerated]
			get
			{
				return _003CHarris500M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Harris500M2
		{
			[CompilerGenerated]
			get
			{
				return _003CHarris500M2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Harris500M3
		{
			[CompilerGenerated]
			get
			{
				return _003CHarris500M3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Necklace1
		{
			[CompilerGenerated]
			get
			{
				return _003CNecklace1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Necklace2
		{
			[CompilerGenerated]
			get
			{
				return _003CNecklace2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Necklace3
		{
			[CompilerGenerated]
			get
			{
				return _003CNecklace3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Necklace4
		{
			[CompilerGenerated]
			get
			{
				return _003CNecklace4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Necklace5
		{
			[CompilerGenerated]
			get
			{
				return _003CNecklace5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Necklace6
		{
			[CompilerGenerated]
			get
			{
				return _003CNecklace6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Laptop1
		{
			[CompilerGenerated]
			get
			{
				return _003CLaptop1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Laptop2
		{
			[CompilerGenerated]
			get
			{
				return _003CLaptop2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Laptop3
		{
			[CompilerGenerated]
			get
			{
				return _003CLaptop3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Laptop4
		{
			[CompilerGenerated]
			get
			{
				return _003CLaptop4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Laptop5
		{
			[CompilerGenerated]
			get
			{
				return _003CLaptop5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Laptop6
		{
			[CompilerGenerated]
			get
			{
				return _003CLaptop6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Console1
		{
			[CompilerGenerated]
			get
			{
				return _003CConsole1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Console2
		{
			[CompilerGenerated]
			get
			{
				return _003CConsole2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Console3
		{
			[CompilerGenerated]
			get
			{
				return _003CConsole3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Console4
		{
			[CompilerGenerated]
			get
			{
				return _003CConsole4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Console5
		{
			[CompilerGenerated]
			get
			{
				return _003CConsole5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Alcohol1
		{
			[CompilerGenerated]
			get
			{
				return _003CAlcohol1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Alcohol2
		{
			[CompilerGenerated]
			get
			{
				return _003CAlcohol2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Alcohol3
		{
			[CompilerGenerated]
			get
			{
				return _003CAlcohol3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Alcohol4
		{
			[CompilerGenerated]
			get
			{
				return _003CAlcohol4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Alcohol5
		{
			[CompilerGenerated]
			get
			{
				return _003CAlcohol5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Alcohol6
		{
			[CompilerGenerated]
			get
			{
				return _003CAlcohol6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Alcohol7
		{
			[CompilerGenerated]
			get
			{
				return _003CAlcohol7_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Alcohol8
		{
			[CompilerGenerated]
			get
			{
				return _003CAlcohol8_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Alcohol9
		{
			[CompilerGenerated]
			get
			{
				return _003CAlcohol9_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Alcohol10
		{
			[CompilerGenerated]
			get
			{
				return _003CAlcohol10_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Alcohol11
		{
			[CompilerGenerated]
			get
			{
				return _003CAlcohol11_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Alcohol12
		{
			[CompilerGenerated]
			get
			{
				return _003CAlcohol12_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Alcohol13
		{
			[CompilerGenerated]
			get
			{
				return _003CAlcohol13_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Alcohol14
		{
			[CompilerGenerated]
			get
			{
				return _003CAlcohol14_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Alcohol15
		{
			[CompilerGenerated]
			get
			{
				return _003CAlcohol15_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Toaster1
		{
			[CompilerGenerated]
			get
			{
				return _003CToaster1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Comics1
		{
			[CompilerGenerated]
			get
			{
				return _003CComics1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Comics2
		{
			[CompilerGenerated]
			get
			{
				return _003CComics2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Comics3
		{
			[CompilerGenerated]
			get
			{
				return _003CComics3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Comics4
		{
			[CompilerGenerated]
			get
			{
				return _003CComics4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Comics5
		{
			[CompilerGenerated]
			get
			{
				return _003CComics5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Journal1
		{
			[CompilerGenerated]
			get
			{
				return _003CJournal1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Journal2
		{
			[CompilerGenerated]
			get
			{
				return _003CJournal2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Journal3
		{
			[CompilerGenerated]
			get
			{
				return _003CJournal3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Journal4
		{
			[CompilerGenerated]
			get
			{
				return _003CJournal4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Journal5
		{
			[CompilerGenerated]
			get
			{
				return _003CJournal5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Hairdryer1
		{
			[CompilerGenerated]
			get
			{
				return _003CHairdryer1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription GraphicsCard1
		{
			[CompilerGenerated]
			get
			{
				return _003CGraphicsCard1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription GraphicsCard2
		{
			[CompilerGenerated]
			get
			{
				return _003CGraphicsCard2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Headphones1
		{
			[CompilerGenerated]
			get
			{
				return _003CHeadphones1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Headphones2
		{
			[CompilerGenerated]
			get
			{
				return _003CHeadphones2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Headphones3
		{
			[CompilerGenerated]
			get
			{
				return _003CHeadphones3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Headphones4
		{
			[CompilerGenerated]
			get
			{
				return _003CHeadphones4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Headphones5
		{
			[CompilerGenerated]
			get
			{
				return _003CHeadphones5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SafeKey1
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeKey1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SafeKey2
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeKey2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SafeKey3
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeKey3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SafeKey4
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeKey4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SafeKey5
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeKey5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SafeKey6
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeKey6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SafeKey7
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeKey7_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SafeKey8
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeKey8_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SafeKey9
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeKey9_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SafeKey10
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeKey10_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SafeKey11
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeKey11_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SafeKey12
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeKey12_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SafeKey13
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeKey13_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SafeKey14
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeKey14_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RoomKey1
		{
			[CompilerGenerated]
			get
			{
				return _003CRoomKey1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RoomKey2
		{
			[CompilerGenerated]
			get
			{
				return _003CRoomKey2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RoomKey3
		{
			[CompilerGenerated]
			get
			{
				return _003CRoomKey3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RoomKey4
		{
			[CompilerGenerated]
			get
			{
				return _003CRoomKey4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RoomKey5
		{
			[CompilerGenerated]
			get
			{
				return _003CRoomKey5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RoomKey6
		{
			[CompilerGenerated]
			get
			{
				return _003CRoomKey6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RoomKey7
		{
			[CompilerGenerated]
			get
			{
				return _003CRoomKey7_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RoomKey8
		{
			[CompilerGenerated]
			get
			{
				return _003CRoomKey8_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RoomKey9
		{
			[CompilerGenerated]
			get
			{
				return _003CRoomKey9_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RoomKey10
		{
			[CompilerGenerated]
			get
			{
				return _003CRoomKey10_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RoomKey11
		{
			[CompilerGenerated]
			get
			{
				return _003CRoomKey11_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RoomKey12
		{
			[CompilerGenerated]
			get
			{
				return _003CRoomKey12_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RoomKey13
		{
			[CompilerGenerated]
			get
			{
				return _003CRoomKey13_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription VipKey1
		{
			[CompilerGenerated]
			get
			{
				return _003CVipKey1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription VipKey2
		{
			[CompilerGenerated]
			get
			{
				return _003CVipKey2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription VipKey3
		{
			[CompilerGenerated]
			get
			{
				return _003CVipKey3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription VipKey4
		{
			[CompilerGenerated]
			get
			{
				return _003CVipKey4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription VipKey5
		{
			[CompilerGenerated]
			get
			{
				return _003CVipKey5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription VipKey6
		{
			[CompilerGenerated]
			get
			{
				return _003CVipKey6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Camera1
		{
			[CompilerGenerated]
			get
			{
				return _003CCamera1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Camera2
		{
			[CompilerGenerated]
			get
			{
				return _003CCamera2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Camera3
		{
			[CompilerGenerated]
			get
			{
				return _003CCamera3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PharmaTools1
		{
			[CompilerGenerated]
			get
			{
				return _003CPharmaTools1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PharmaTools2
		{
			[CompilerGenerated]
			get
			{
				return _003CPharmaTools2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PharmaTools3
		{
			[CompilerGenerated]
			get
			{
				return _003CPharmaTools3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PharmaTools4
		{
			[CompilerGenerated]
			get
			{
				return _003CPharmaTools4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PharmaTools5
		{
			[CompilerGenerated]
			get
			{
				return _003CPharmaTools5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PharmaTools6
		{
			[CompilerGenerated]
			get
			{
				return _003CPharmaTools6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription JewelryPouch1
		{
			[CompilerGenerated]
			get
			{
				return _003CJewelryPouch1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription AntiqueSet1
		{
			[CompilerGenerated]
			get
			{
				return _003CAntiqueSet1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PictureFake1
		{
			[CompilerGenerated]
			get
			{
				return _003CPictureFake1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PictureTube1
		{
			[CompilerGenerated]
			get
			{
				return _003CPictureTube1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PictureTube2
		{
			[CompilerGenerated]
			get
			{
				return _003CPictureTube2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PictureTube3
		{
			[CompilerGenerated]
			get
			{
				return _003CPictureTube3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription ElectronicsBox1
		{
			[CompilerGenerated]
			get
			{
				return _003CElectronicsBox1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription AlcoholBox1
		{
			[CompilerGenerated]
			get
			{
				return _003CAlcoholBox1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarSpareParts1
		{
			[CompilerGenerated]
			get
			{
				return _003CCarSpareParts1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PharmaPack1
		{
			[CompilerGenerated]
			get
			{
				return _003CPharmaPack1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription EquipCarbine1
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipCarbine1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription EquipCarbine2
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipCarbine2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription EquipCarbine3
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipCarbine3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription EquipCarbine4
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipCarbine4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription WeaponpartsBox1
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponpartsBox1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Gunpowder1
		{
			[CompilerGenerated]
			get
			{
				return _003CGunpowder1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Gunpowder2
		{
			[CompilerGenerated]
			get
			{
				return _003CGunpowder2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Gunpowder3
		{
			[CompilerGenerated]
			get
			{
				return _003CGunpowder3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription WeaponTrinket1
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponTrinket1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription WeaponTrinket2
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponTrinket2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription WeaponTrinket3
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponTrinket3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription WeaponTrinket4
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponTrinket4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription WeaponTrinket5
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponTrinket5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription WeaponTrinket6
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponTrinket6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription WeaponTrinket7
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponTrinket7_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Rc556M1
		{
			[CompilerGenerated]
			get
			{
				return _003CRc556M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Rc556M2
		{
			[CompilerGenerated]
			get
			{
				return _003CRc556M2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Rc556M3
		{
			[CompilerGenerated]
			get
			{
				return _003CRc556M3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription StarhM1
		{
			[CompilerGenerated]
			get
			{
				return _003CStarhM1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription StarhM2
		{
			[CompilerGenerated]
			get
			{
				return _003CStarhM2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription StarhM3
		{
			[CompilerGenerated]
			get
			{
				return _003CStarhM3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SrreaperM1
		{
			[CompilerGenerated]
			get
			{
				return _003CSrreaperM1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SrreaperM2
		{
			[CompilerGenerated]
			get
			{
				return _003CSrreaperM2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SrreaperM3
		{
			[CompilerGenerated]
			get
			{
				return _003CSrreaperM3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription ApscalarM1
		{
			[CompilerGenerated]
			get
			{
				return _003CApscalarM1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription ApscalarM2
		{
			[CompilerGenerated]
			get
			{
				return _003CApscalarM2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription ApscalarM3
		{
			[CompilerGenerated]
			get
			{
				return _003CApscalarM3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Pdw90M1
		{
			[CompilerGenerated]
			get
			{
				return _003CPdw90M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Pdw90M2
		{
			[CompilerGenerated]
			get
			{
				return _003CPdw90M2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Pdw90M3
		{
			[CompilerGenerated]
			get
			{
				return _003CPdw90M3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Ordr12M1
		{
			[CompilerGenerated]
			get
			{
				return _003COrdr12M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Ordr12M2
		{
			[CompilerGenerated]
			get
			{
				return _003COrdr12M2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Ordr12M3
		{
			[CompilerGenerated]
			get
			{
				return _003COrdr12M3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Lbr44M1
		{
			[CompilerGenerated]
			get
			{
				return _003CLbr44M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Lbr44M2
		{
			[CompilerGenerated]
			get
			{
				return _003CLbr44M2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription GoldBar1
		{
			[CompilerGenerated]
			get
			{
				return _003CGoldBar1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Gemstone1
		{
			[CompilerGenerated]
			get
			{
				return _003CGemstone1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Gemstone2
		{
			[CompilerGenerated]
			get
			{
				return _003CGemstone2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Gemstone3
		{
			[CompilerGenerated]
			get
			{
				return _003CGemstone3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Gemstone4
		{
			[CompilerGenerated]
			get
			{
				return _003CGemstone4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Gemstone5
		{
			[CompilerGenerated]
			get
			{
				return _003CGemstone5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Perfume1
		{
			[CompilerGenerated]
			get
			{
				return _003CPerfume1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Perfume2
		{
			[CompilerGenerated]
			get
			{
				return _003CPerfume2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Perfume3
		{
			[CompilerGenerated]
			get
			{
				return _003CPerfume3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Perfume4
		{
			[CompilerGenerated]
			get
			{
				return _003CPerfume4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Perfume5
		{
			[CompilerGenerated]
			get
			{
				return _003CPerfume5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Vinyl1
		{
			[CompilerGenerated]
			get
			{
				return _003CVinyl1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Vinyl2
		{
			[CompilerGenerated]
			get
			{
				return _003CVinyl2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Condoms1
		{
			[CompilerGenerated]
			get
			{
				return _003CCondoms1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Condoms2
		{
			[CompilerGenerated]
			get
			{
				return _003CCondoms2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Condoms3
		{
			[CompilerGenerated]
			get
			{
				return _003CCondoms3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Condoms4
		{
			[CompilerGenerated]
			get
			{
				return _003CCondoms4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Condoms5
		{
			[CompilerGenerated]
			get
			{
				return _003CCondoms5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription BaseballCard1
		{
			[CompilerGenerated]
			get
			{
				return _003CBaseballCard1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription BaseballCard2
		{
			[CompilerGenerated]
			get
			{
				return _003CBaseballCard2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription BaseballCard3
		{
			[CompilerGenerated]
			get
			{
				return _003CBaseballCard3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription BaseballCard4
		{
			[CompilerGenerated]
			get
			{
				return _003CBaseballCard4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription BaseballCard5
		{
			[CompilerGenerated]
			get
			{
				return _003CBaseballCard5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription BaseballCard6
		{
			[CompilerGenerated]
			get
			{
				return _003CBaseballCard6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PokerCards1
		{
			[CompilerGenerated]
			get
			{
				return _003CPokerCards1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PokerCards2
		{
			[CompilerGenerated]
			get
			{
				return _003CPokerCards2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PokerCards3
		{
			[CompilerGenerated]
			get
			{
				return _003CPokerCards3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PokerCards4
		{
			[CompilerGenerated]
			get
			{
				return _003CPokerCards4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PokerCards5
		{
			[CompilerGenerated]
			get
			{
				return _003CPokerCards5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Drugs1
		{
			[CompilerGenerated]
			get
			{
				return _003CDrugs1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Drugs2
		{
			[CompilerGenerated]
			get
			{
				return _003CDrugs2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Drugs3
		{
			[CompilerGenerated]
			get
			{
				return _003CDrugs3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Drugs4
		{
			[CompilerGenerated]
			get
			{
				return _003CDrugs4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Drugs5
		{
			[CompilerGenerated]
			get
			{
				return _003CDrugs5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription DrugsBricket1
		{
			[CompilerGenerated]
			get
			{
				return _003CDrugsBricket1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Drugs6
		{
			[CompilerGenerated]
			get
			{
				return _003CDrugs6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Drill1
		{
			[CompilerGenerated]
			get
			{
				return _003CDrill1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription MiniDrill1
		{
			[CompilerGenerated]
			get
			{
				return _003CMiniDrill1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Antique1
		{
			[CompilerGenerated]
			get
			{
				return _003CAntique1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Antique2
		{
			[CompilerGenerated]
			get
			{
				return _003CAntique2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Antique3
		{
			[CompilerGenerated]
			get
			{
				return _003CAntique3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Antique4
		{
			[CompilerGenerated]
			get
			{
				return _003CAntique4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Antique5
		{
			[CompilerGenerated]
			get
			{
				return _003CAntique5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Antique6
		{
			[CompilerGenerated]
			get
			{
				return _003CAntique6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Toy1
		{
			[CompilerGenerated]
			get
			{
				return _003CToy1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Toy2
		{
			[CompilerGenerated]
			get
			{
				return _003CToy2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Toy3
		{
			[CompilerGenerated]
			get
			{
				return _003CToy3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Toy4
		{
			[CompilerGenerated]
			get
			{
				return _003CToy4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Toy5
		{
			[CompilerGenerated]
			get
			{
				return _003CToy5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Lighter1
		{
			[CompilerGenerated]
			get
			{
				return _003CLighter1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Lighter2
		{
			[CompilerGenerated]
			get
			{
				return _003CLighter2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Lighter3
		{
			[CompilerGenerated]
			get
			{
				return _003CLighter3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Lighter4
		{
			[CompilerGenerated]
			get
			{
				return _003CLighter4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Lighter5
		{
			[CompilerGenerated]
			get
			{
				return _003CLighter5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Cigar1
		{
			[CompilerGenerated]
			get
			{
				return _003CCigar1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Cigar2
		{
			[CompilerGenerated]
			get
			{
				return _003CCigar2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Cigar3
		{
			[CompilerGenerated]
			get
			{
				return _003CCigar3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Vial1
		{
			[CompilerGenerated]
			get
			{
				return _003CVial1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Vial2
		{
			[CompilerGenerated]
			get
			{
				return _003CVial2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Vial3
		{
			[CompilerGenerated]
			get
			{
				return _003CVial3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Vial4
		{
			[CompilerGenerated]
			get
			{
				return _003CVial4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Vial5
		{
			[CompilerGenerated]
			get
			{
				return _003CVial5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Vial6
		{
			[CompilerGenerated]
			get
			{
				return _003CVial6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Vial7
		{
			[CompilerGenerated]
			get
			{
				return _003CVial7_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Vest4M1
		{
			[CompilerGenerated]
			get
			{
				return _003CVest4M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Vest5M1
		{
			[CompilerGenerated]
			get
			{
				return _003CVest5M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Painkiller1
		{
			[CompilerGenerated]
			get
			{
				return _003CPainkiller1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Painkiller2
		{
			[CompilerGenerated]
			get
			{
				return _003CPainkiller2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Afak1
		{
			[CompilerGenerated]
			get
			{
				return _003CAfak1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Equipment1
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipment1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Equipment2
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipment2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Equipment3
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipment3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Equipment4
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipment4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Equipment5
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipment5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Equipment6
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipment6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Equipment7
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipment7_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Equipment8
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipment8_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Equipment9
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipment9_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Equipment10
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipment10_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Equipment11
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipment11_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Equipment12
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipment12_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Burner1
		{
			[CompilerGenerated]
			get
			{
				return _003CBurner1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Burner2
		{
			[CompilerGenerated]
			get
			{
				return _003CBurner2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Burner3
		{
			[CompilerGenerated]
			get
			{
				return _003CBurner3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription WeaponCleaning1
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponCleaning1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription WeaponCleaning2
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponCleaning2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription WeaponCleaning3
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponCleaning3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription GunGrease1
		{
			[CompilerGenerated]
			get
			{
				return _003CGunGrease1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription GunGrease2
		{
			[CompilerGenerated]
			get
			{
				return _003CGunGrease2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription GunGrease3
		{
			[CompilerGenerated]
			get
			{
				return _003CGunGrease3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Blade1
		{
			[CompilerGenerated]
			get
			{
				return _003CBlade1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Blade2
		{
			[CompilerGenerated]
			get
			{
				return _003CBlade2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Blade3
		{
			[CompilerGenerated]
			get
			{
				return _003CBlade3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Blade4
		{
			[CompilerGenerated]
			get
			{
				return _003CBlade4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Blade5
		{
			[CompilerGenerated]
			get
			{
				return _003CBlade5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Blade6
		{
			[CompilerGenerated]
			get
			{
				return _003CBlade6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription FluffyCuffs1
		{
			[CompilerGenerated]
			get
			{
				return _003CFluffyCuffs1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Dildo1
		{
			[CompilerGenerated]
			get
			{
				return _003CDildo1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarParts1
		{
			[CompilerGenerated]
			get
			{
				return _003CCarParts1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarParts2
		{
			[CompilerGenerated]
			get
			{
				return _003CCarParts2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarParts3
		{
			[CompilerGenerated]
			get
			{
				return _003CCarParts3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarParts4
		{
			[CompilerGenerated]
			get
			{
				return _003CCarParts4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarParts5
		{
			[CompilerGenerated]
			get
			{
				return _003CCarParts5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarParts6
		{
			[CompilerGenerated]
			get
			{
				return _003CCarParts6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarParts7
		{
			[CompilerGenerated]
			get
			{
				return _003CCarParts7_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarParts8
		{
			[CompilerGenerated]
			get
			{
				return _003CCarParts8_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarTrinket1
		{
			[CompilerGenerated]
			get
			{
				return _003CCarTrinket1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarTrinket2
		{
			[CompilerGenerated]
			get
			{
				return _003CCarTrinket2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarTrinket3
		{
			[CompilerGenerated]
			get
			{
				return _003CCarTrinket3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarTrinket4
		{
			[CompilerGenerated]
			get
			{
				return _003CCarTrinket4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarTrinket5
		{
			[CompilerGenerated]
			get
			{
				return _003CCarTrinket5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarTrinket6
		{
			[CompilerGenerated]
			get
			{
				return _003CCarTrinket6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarDevice1
		{
			[CompilerGenerated]
			get
			{
				return _003CCarDevice1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarDevice2
		{
			[CompilerGenerated]
			get
			{
				return _003CCarDevice2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarDevice3
		{
			[CompilerGenerated]
			get
			{
				return _003CCarDevice3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarDevice4
		{
			[CompilerGenerated]
			get
			{
				return _003CCarDevice4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarDevice5
		{
			[CompilerGenerated]
			get
			{
				return _003CCarDevice5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarDevice6
		{
			[CompilerGenerated]
			get
			{
				return _003CCarDevice6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription FragGrenade1
		{
			[CompilerGenerated]
			get
			{
				return _003CFragGrenade1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription GasGrenade1
		{
			[CompilerGenerated]
			get
			{
				return _003CGasGrenade1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SmokeGrenade1
		{
			[CompilerGenerated]
			get
			{
				return _003CSmokeGrenade1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription FlashGrenade1
		{
			[CompilerGenerated]
			get
			{
				return _003CFlashGrenade1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription StorageLockpick1
		{
			[CompilerGenerated]
			get
			{
				return _003CStorageLockpick1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Tag12kM1
		{
			[CompilerGenerated]
			get
			{
				return _003CTag12kM1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Tag12kM2
		{
			[CompilerGenerated]
			get
			{
				return _003CTag12kM2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Tag12kM3
		{
			[CompilerGenerated]
			get
			{
				return _003CTag12kM3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Drm14M1
		{
			[CompilerGenerated]
			get
			{
				return _003CDrm14M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Drm14M2
		{
			[CompilerGenerated]
			get
			{
				return _003CDrm14M2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Drm14M3
		{
			[CompilerGenerated]
			get
			{
				return _003CDrm14M3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Mc10M1
		{
			[CompilerGenerated]
			get
			{
				return _003CMc10M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Mc10M2
		{
			[CompilerGenerated]
			get
			{
				return _003CMc10M2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Mc10M3
		{
			[CompilerGenerated]
			get
			{
				return _003CMc10M3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription FukurouTensa
		{
			[CompilerGenerated]
			get
			{
				return _003CFukurouTensa_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription LonghornVan
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornVan_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RoyalE
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalE_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription LonghornTitan
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornTitan_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RoyalJ
		{
			[CompilerGenerated]
			get
			{
				return _003CRoyalJ_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription LonghornWild
		{
			[CompilerGenerated]
			get
			{
				return _003CLonghornWild_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription BulettiSoltempra
		{
			[CompilerGenerated]
			get
			{
				return _003CBulettiSoltempra_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RomanovR8
		{
			[CompilerGenerated]
			get
			{
				return _003CRomanovR8_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Home1
		{
			[CompilerGenerated]
			get
			{
				return _003CHome1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Home2
		{
			[CompilerGenerated]
			get
			{
				return _003CHome2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Home3
		{
			[CompilerGenerated]
			get
			{
				return _003CHome3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Wall1
		{
			[CompilerGenerated]
			get
			{
				return _003CWall1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Wall2
		{
			[CompilerGenerated]
			get
			{
				return _003CWall2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Wall3
		{
			[CompilerGenerated]
			get
			{
				return _003CWall3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Wall4
		{
			[CompilerGenerated]
			get
			{
				return _003CWall4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarGarage1
		{
			[CompilerGenerated]
			get
			{
				return _003CCarGarage1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarGarage2
		{
			[CompilerGenerated]
			get
			{
				return _003CCarGarage2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription HelicopterGarage1
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterGarage1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CryptoFarm1
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoFarm1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription NarcoFarm1
		{
			[CompilerGenerated]
			get
			{
				return _003CNarcoFarm1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription MethLab1
		{
			[CompilerGenerated]
			get
			{
				return _003CMethLab1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription StorageBuilding1
		{
			[CompilerGenerated]
			get
			{
				return _003CStorageBuilding1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription WorkshopBuilding1
		{
			[CompilerGenerated]
			get
			{
				return _003CWorkshopBuilding1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarLift1
		{
			[CompilerGenerated]
			get
			{
				return _003CCarLift1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoWorkbench1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoWorkbench1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoWorkbenchLabTable1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoWorkbenchLabTable1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoExchangeWorkbench1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbench1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Storage1
		{
			[CompilerGenerated]
			get
			{
				return _003CStorage1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Storage2
		{
			[CompilerGenerated]
			get
			{
				return _003CStorage2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Storage3
		{
			[CompilerGenerated]
			get
			{
				return _003CStorage3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Storage4
		{
			[CompilerGenerated]
			get
			{
				return _003CStorage4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Storage5
		{
			[CompilerGenerated]
			get
			{
				return _003CStorage5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Storage6
		{
			[CompilerGenerated]
			get
			{
				return _003CStorage6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Shelving1
		{
			[CompilerGenerated]
			get
			{
				return _003CShelving1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Shelving2
		{
			[CompilerGenerated]
			get
			{
				return _003CShelving2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Shelving3
		{
			[CompilerGenerated]
			get
			{
				return _003CShelving3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Shelving4
		{
			[CompilerGenerated]
			get
			{
				return _003CShelving4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Shelving5
		{
			[CompilerGenerated]
			get
			{
				return _003CShelving5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Shelving6
		{
			[CompilerGenerated]
			get
			{
				return _003CShelving6_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoWorkbenchSlot1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoWorkbenchSlot1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoWorkbenchToolbox1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoWorkbenchToolbox1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoWorkbenchPlasmaCutter1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoWorkbenchPlasmaCutter1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoWorkbenchCircularSaw1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoWorkbenchCircularSaw1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoExchangeWorkbenchSpeedupUpgrade1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbenchSpeedupUpgrade1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoExchangeWorkbenchSpeedupUpgrade2
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbenchSpeedupUpgrade2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoExchangeWorkbenchAdditionalSlotUpgrade
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbenchAdditionalSlotUpgrade_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoExchangeWorkbenchAdditionalDoubleSlotUpgrade
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbenchAdditionalDoubleSlotUpgrade_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CollectionUpgrade1
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionUpgrade1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CollectionUpgrade2
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionUpgrade2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CollectionUpgrade3
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionUpgrade3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription MoneyWorkbenchSpeedup1
		{
			[CompilerGenerated]
			get
			{
				return _003CMoneyWorkbenchSpeedup1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription MoneyWorkbenchSpeedup2
		{
			[CompilerGenerated]
			get
			{
				return _003CMoneyWorkbenchSpeedup2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription MoneyWorkbenchSpeedup3
		{
			[CompilerGenerated]
			get
			{
				return _003CMoneyWorkbenchSpeedup3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Garbage1
		{
			[CompilerGenerated]
			get
			{
				return _003CGarbage1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Garbage2
		{
			[CompilerGenerated]
			get
			{
				return _003CGarbage2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Garbage3
		{
			[CompilerGenerated]
			get
			{
				return _003CGarbage3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Garbage4
		{
			[CompilerGenerated]
			get
			{
				return _003CGarbage4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarPoliceRadio1
		{
			[CompilerGenerated]
			get
			{
				return _003CCarPoliceRadio1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarEcu1
		{
			[CompilerGenerated]
			get
			{
				return _003CCarEcu1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarEcu2
		{
			[CompilerGenerated]
			get
			{
				return _003CCarEcu2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarEcu3
		{
			[CompilerGenerated]
			get
			{
				return _003CCarEcu3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarTurbocharger1
		{
			[CompilerGenerated]
			get
			{
				return _003CCarTurbocharger1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarTurbocharger2
		{
			[CompilerGenerated]
			get
			{
				return _003CCarTurbocharger2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarEngineCooling1
		{
			[CompilerGenerated]
			get
			{
				return _003CCarEngineCooling1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarEngineCooling2
		{
			[CompilerGenerated]
			get
			{
				return _003CCarEngineCooling2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarSuspension1
		{
			[CompilerGenerated]
			get
			{
				return _003CCarSuspension1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarSuspension2
		{
			[CompilerGenerated]
			get
			{
				return _003CCarSuspension2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarSteeringRack1
		{
			[CompilerGenerated]
			get
			{
				return _003CCarSteeringRack1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarSteeringRack2
		{
			[CompilerGenerated]
			get
			{
				return _003CCarSteeringRack2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription GrenadeLauncherShell1
		{
			[CompilerGenerated]
			get
			{
				return _003CGrenadeLauncherShell1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription YachtKey1
		{
			[CompilerGenerated]
			get
			{
				return _003CYachtKey1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription UvLamp3
		{
			[CompilerGenerated]
			get
			{
				return _003CUvLamp3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription WaterPump2
		{
			[CompilerGenerated]
			get
			{
				return _003CWaterPump2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Fan1
		{
			[CompilerGenerated]
			get
			{
				return _003CFan1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoChargeWorkbenchUpgradeEvaporator1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenchUpgradeEvaporator1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoChargeWorkbenchUpgradeRefrigerant1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenchUpgradeRefrigerant1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoOpenWorkbenchUpgradeAdditionalSlot2
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoOpenWorkbenchUpgradeAdditionalSlot2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription DepositBox1Cumulative
		{
			[CompilerGenerated]
			get
			{
				return _003CDepositBox1Cumulative_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription DepositBox1Full
		{
			[CompilerGenerated]
			get
			{
				return _003CDepositBox1Full_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Usb1Cumulative
		{
			[CompilerGenerated]
			get
			{
				return _003CUsb1Cumulative_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Usb1Full
		{
			[CompilerGenerated]
			get
			{
				return _003CUsb1Full_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Tablet1Cumulative
		{
			[CompilerGenerated]
			get
			{
				return _003CTablet1Cumulative_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Tablet1Full
		{
			[CompilerGenerated]
			get
			{
				return _003CTablet1Full_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoManifest1Cumulative
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoManifest1Cumulative_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoManifest1Full
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoManifest1Full_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoManifest2Cumulative
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoManifest2Cumulative_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoManifest2Full
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoManifest2Full_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoManifest3Cumulative
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoManifest3Cumulative_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoManifest3Full
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoManifest3Full_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription ActionCamera1Cumulative
		{
			[CompilerGenerated]
			get
			{
				return _003CActionCamera1Cumulative_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription ActionCamera1Full
		{
			[CompilerGenerated]
			get
			{
				return _003CActionCamera1Full_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription ActionCamera2Cumulative
		{
			[CompilerGenerated]
			get
			{
				return _003CActionCamera2Cumulative_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription ActionCamera2Full
		{
			[CompilerGenerated]
			get
			{
				return _003CActionCamera2Full_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription ActionCamera3Cumulative
		{
			[CompilerGenerated]
			get
			{
				return _003CActionCamera3Cumulative_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription ActionCamera3Full
		{
			[CompilerGenerated]
			get
			{
				return _003CActionCamera3Full_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarInventory1
		{
			[CompilerGenerated]
			get
			{
				return _003CCarInventory1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarInventory2
		{
			[CompilerGenerated]
			get
			{
				return _003CCarInventory2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarInventory3
		{
			[CompilerGenerated]
			get
			{
				return _003CCarInventory3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarCargo1
		{
			[CompilerGenerated]
			get
			{
				return _003CCarCargo1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CarCargo2
		{
			[CompilerGenerated]
			get
			{
				return _003CCarCargo2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription DefenseModule1
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseModule1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription DefenseModule2
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseModule2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription DefenseModule3
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseModule3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PersonalAlarm1
		{
			[CompilerGenerated]
			get
			{
				return _003CPersonalAlarm1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription LocationAlarm1
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationAlarm1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription ClanAlarm1
		{
			[CompilerGenerated]
			get
			{
				return _003CClanAlarm1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription EggFaberge1
		{
			[CompilerGenerated]
			get
			{
				return _003CEggFaberge1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription AutoFlipper1
		{
			[CompilerGenerated]
			get
			{
				return _003CAutoFlipper1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Decoder1
		{
			[CompilerGenerated]
			get
			{
				return _003CDecoder1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Decoder2
		{
			[CompilerGenerated]
			get
			{
				return _003CDecoder2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Decoder3
		{
			[CompilerGenerated]
			get
			{
				return _003CDecoder3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription FirstAidCabinet1
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstAidCabinet1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SettlementSale1
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementSale1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SettlementSale2
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementSale2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SettlementSale3
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementSale3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PlotSale1
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotSale1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PlotSale2
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotSale2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PlotSale3
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotSale3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PoliceBadge1
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceBadge1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PoliceBadge2
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceBadge2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PoliceBadge3
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceBadge3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CryptoWorkbench1
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbench1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription VideoCard1
		{
			[CompilerGenerated]
			get
			{
				return _003CVideoCard1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription BrokenVideoCard
		{
			[CompilerGenerated]
			get
			{
				return _003CBrokenVideoCard_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CryptoWallet
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWallet_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CryptoWorkbenchSpeedupUpgrade
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbenchSpeedupUpgrade_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CryptoWorkbenchCoolingUpgrade
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbenchCoolingUpgrade_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoProductionWorkbench1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbench1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoProductionWorkbench2
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbench2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoProductionWorkbench3
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbench3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoProductionWorkbenchUpgradeEngine1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchUpgradeEngine1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoProductionWorkbenchUpgradeThermometer1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchUpgradeThermometer1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoProductionWorkbenchUpgradeConverter1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchUpgradeConverter1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Vulture50M1
		{
			[CompilerGenerated]
			get
			{
				return _003CVulture50M1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Vulture50M2
		{
			[CompilerGenerated]
			get
			{
				return _003CVulture50M2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription PoliceEvidence1
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceEvidence1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription GlassCutter1
		{
			[CompilerGenerated]
			get
			{
				return _003CGlassCutter1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoChargeWorkbenchGardenBed
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenchGardenBed_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoChargeWorkbenchLabFreezer1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenchLabFreezer1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoChargeWorkbenchLabFreezer2
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenchLabFreezer2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CargoChargeWorkbenchLabFreezer3
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenchLabFreezer3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription LotteryTicket1
		{
			[CompilerGenerated]
			get
			{
				return _003CLotteryTicket1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription LotteryTicketLow1
		{
			[CompilerGenerated]
			get
			{
				return _003CLotteryTicketLow1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription LotteryTicketMedium1
		{
			[CompilerGenerated]
			get
			{
				return _003CLotteryTicketMedium1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription LotteryTicketHigh1
		{
			[CompilerGenerated]
			get
			{
				return _003CLotteryTicketHigh1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription LotteryTicketJackpot1
		{
			[CompilerGenerated]
			get
			{
				return _003CLotteryTicketJackpot1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Wallet1
		{
			[CompilerGenerated]
			get
			{
				return _003CWallet1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Figurine1
		{
			[CompilerGenerated]
			get
			{
				return _003CFigurine1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Package1
		{
			[CompilerGenerated]
			get
			{
				return _003CPackage1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Cube1
		{
			[CompilerGenerated]
			get
			{
				return _003CCube1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Cube2
		{
			[CompilerGenerated]
			get
			{
				return _003CCube2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Cube3
		{
			[CompilerGenerated]
			get
			{
				return _003CCube3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Cube4
		{
			[CompilerGenerated]
			get
			{
				return _003CCube4_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription Cube5
		{
			[CompilerGenerated]
			get
			{
				return _003CCube5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription BushDrugs1
		{
			[CompilerGenerated]
			get
			{
				return _003CBushDrugs1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription BushDrugs2
		{
			[CompilerGenerated]
			get
			{
				return _003CBushDrugs2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription BushDrugs3
		{
			[CompilerGenerated]
			get
			{
				return _003CBushDrugs3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription LabCrystal1
		{
			[CompilerGenerated]
			get
			{
				return _003CLabCrystal1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription LabCrystal2
		{
			[CompilerGenerated]
			get
			{
				return _003CLabCrystal2_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription LabCrystal3
		{
			[CompilerGenerated]
			get
			{
				return _003CLabCrystal3_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RouletteChip1
		{
			[CompilerGenerated]
			get
			{
				return _003CRouletteChip1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RouletteChip5
		{
			[CompilerGenerated]
			get
			{
				return _003CRouletteChip5_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RouletteChip25
		{
			[CompilerGenerated]
			get
			{
				return _003CRouletteChip25_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RouletteChip50
		{
			[CompilerGenerated]
			get
			{
				return _003CRouletteChip50_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription RouletteChip100
		{
			[CompilerGenerated]
			get
			{
				return _003CRouletteChip100_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription CollectionTable
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionTable_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription EvictPlot1
		{
			[CompilerGenerated]
			get
			{
				return _003CEvictPlot1_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription BoltCutter
		{
			[CompilerGenerated]
			get
			{
				return _003CBoltCutter_003Ek__BackingField;
			}
		}

		public static InventoryItemDescription SuperBoltCutter
		{
			[CompilerGenerated]
			get
			{
				return _003CSuperBoltCutter_003Ek__BackingField;
			}
		}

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
}
