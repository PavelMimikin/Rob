using Framework.Replication.Enum;
using Models.References.Achievement;
using Models.References.GrandHeist;
using Models.References.Inventory;
using Models.References.LootObject;
using Models.References.LootObject.Generated;

namespace Models.ReferencesProject.Descriptions.LootObject;

public static class LootObjectItemDescriptions
{
	private static readonly Enum<LootObjectItemDescription> _enum;

	public static ReadOnlyEnum<LootObjectItemDescription> Enum => null;

	public static LootObjectItemDescription Cash { get; }

	public static LootObjectItemDescription TrashPicture1 { get; }

	public static LootObjectItemDescription TrashPicture2 { get; }

	public static LootObjectItemDescription TrashPicture3 { get; }

	public static LootObjectItemDescription TrashPicture4 { get; }

	public static LootObjectItemDescription TrashPicture5 { get; }

	public static LootObjectItemDescription TrashPicture6 { get; }

	public static LootObjectItemDescription TrashPicture7 { get; }

	public static LootObjectItemDescription TrashPicture8 { get; }

	public static LootObjectItemDescription TrashPicture9 { get; }

	public static LootObjectItemDescription TrashPicture10 { get; }

	public static LootObjectItemDescription TrashPicture11 { get; }

	public static LootObjectItemDescription OriginalPicture1 { get; }

	public static LootObjectItemDescription OriginalPicture2 { get; }

	public static LootObjectItemDescription OriginalPicture3 { get; }

	public static LootObjectItemDescription OriginalPicture4 { get; }

	public static LootObjectItemDescription OriginalPicture5 { get; }

	public static LootObjectItemDescription OriginalPicture6 { get; }

	public static LootObjectItemDescription OriginalPicture7 { get; }

	public static LootObjectItemDescription OriginalPicture8 { get; }

	public static LootObjectItemDescription OriginalPicture9 { get; }

	public static LootObjectItemDescription OriginalPicture10 { get; }

	public static LootObjectItemDescription OriginalPicture11 { get; }

	public static LootObjectItemDescription Lmg { get; }

	public static LootObjectItemDescription Dp9M1 { get; }

	public static LootObjectItemDescription Dp9M2 { get; }

	public static LootObjectItemDescription Jp7M1 { get; }

	public static LootObjectItemDescription Jp7M2 { get; }

	public static LootObjectItemDescription Jp7M3 { get; }

	public static LootObjectItemDescription Mc10M1 { get; }

	public static LootObjectItemDescription Mc10M2 { get; }

	public static LootObjectItemDescription Mc10M3 { get; }

	public static LootObjectItemDescription Kl545M1 { get; }

	public static LootObjectItemDescription Kl545M2 { get; }

	public static LootObjectItemDescription Kl545M3 { get; }

	public static LootObjectItemDescription Ordr12M1 { get; }

	public static LootObjectItemDescription Ordr12M2 { get; }

	public static LootObjectItemDescription Ordr12M3 { get; }

	public static LootObjectItemDescription Tag12Km1 { get; }

	public static LootObjectItemDescription Tag12Km2 { get; }

	public static LootObjectItemDescription Tag12Km3 { get; }

	public static LootObjectItemDescription Pdw90M1 { get; }

	public static LootObjectItemDescription Pdw90M2 { get; }

	public static LootObjectItemDescription Pdw90M3 { get; }

	public static LootObjectItemDescription ApScalarM1 { get; }

	public static LootObjectItemDescription ApScalarM2 { get; }

	public static LootObjectItemDescription ApScalarM3 { get; }

	public static LootObjectItemDescription StarhM1 { get; }

	public static LootObjectItemDescription StarhM2 { get; }

	public static LootObjectItemDescription StarhM3 { get; }

	public static LootObjectItemDescription SrReaperM1 { get; }

	public static LootObjectItemDescription SrReaperM2 { get; }

	public static LootObjectItemDescription SrReaperM3 { get; }

	public static LootObjectItemDescription Drm14M1 { get; }

	public static LootObjectItemDescription Drm14M2 { get; }

	public static LootObjectItemDescription Drm14M3 { get; }

	public static LootObjectItemDescription Harris500M1 { get; }

	public static LootObjectItemDescription Harris500M2 { get; }

	public static LootObjectItemDescription Harris500M3 { get; }

	public static LootObjectItemDescription Cb45M1 { get; }

	public static LootObjectItemDescription Cb45M2 { get; }

	public static LootObjectItemDescription Cb45M3 { get; }

	public static LootObjectItemDescription Lbr44M1 { get; }

	public static LootObjectItemDescription Lbr44M2 { get; }

	public static LootObjectItemDescription Vulture50M1 { get; }

	public static LootObjectItemDescription Vulture50M2 { get; }

	public static LootObjectItemDescription Rc556M1 { get; }

	public static LootObjectItemDescription Rc556M2 { get; }

	public static LootObjectItemDescription Rc556M3 { get; }

	public static LootObjectItemDescription Vest1Mk1 { get; }

	public static LootObjectItemDescription Vest2Mk1 { get; }

	public static LootObjectItemDescription Vest3Mk1 { get; }

	public static LootObjectItemDescription Vest4Mk1 { get; }

	public static LootObjectItemDescription Vest5Mk1 { get; }

	public static LootObjectItemDescription Syringe { get; }

	public static LootObjectItemDescription PistolAmmo { get; }

	public static LootObjectItemDescription MpAmmo { get; }

	public static LootObjectItemDescription ShotgunAmmo { get; }

	public static LootObjectItemDescription RifleAmmo { get; }

	public static LootObjectItemDescription ArmorPlate_0 { get; }

	public static LootObjectItemDescription FragGrenade1 { get; }

	public static LootObjectItemDescription GasGrenade1 { get; }

	public static LootObjectItemDescription FlashGrenade1 { get; }

	public static LootObjectItemDescription SmokeGrenade1 { get; }

	public static LootObjectItemDescription Alcohol0 { get; }

	public static LootObjectItemDescription Alcohol1 { get; }

	public static LootObjectItemDescription Alcohol2 { get; }

	public static LootObjectItemDescription Alcohol3 { get; }

	public static LootObjectItemDescription Alcohol4 { get; }

	public static LootObjectItemDescription Alcohol5 { get; }

	public static LootObjectItemDescription Alcohol6 { get; }

	public static LootObjectItemDescription Alcohol7 { get; }

	public static LootObjectItemDescription Alcohol8 { get; }

	public static LootObjectItemDescription Alcohol9 { get; }

	public static LootObjectItemDescription Alcohol10 { get; }

	public static LootObjectItemDescription Alcohol11 { get; }

	public static LootObjectItemDescription Alcohol12 { get; }

	public static LootObjectItemDescription Alcohol13 { get; }

	public static LootObjectItemDescription Alcohol14 { get; }

	public static LootObjectItemDescription Comics1 { get; }

	public static LootObjectItemDescription Comics2 { get; }

	public static LootObjectItemDescription Comics3 { get; }

	public static LootObjectItemDescription Comics4 { get; }

	public static LootObjectItemDescription Comics5 { get; }

	public static LootObjectItemDescription Antique1 { get; }

	public static LootObjectItemDescription Antique2 { get; }

	public static LootObjectItemDescription Antique3 { get; }

	public static LootObjectItemDescription Antique4 { get; }

	public static LootObjectItemDescription Antique5 { get; }

	public static LootObjectItemDescription Antique6 { get; }

	public static LootObjectItemDescription GameConsole0 { get; }

	public static LootObjectItemDescription GameConsole1 { get; }

	public static LootObjectItemDescription GameConsole2 { get; }

	public static LootObjectItemDescription GameConsole3 { get; }

	public static LootObjectItemDescription Hairdryer { get; }

	public static LootObjectItemDescription Phone1 { get; }

	public static LootObjectItemDescription Phone2 { get; }

	public static LootObjectItemDescription Phone3 { get; }

	public static LootObjectItemDescription Phone4 { get; }

	public static LootObjectItemDescription Phone5 { get; }

	public static LootObjectItemDescription Cigar0 { get; }

	public static LootObjectItemDescription Cigar1 { get; }

	public static LootObjectItemDescription Cigar2 { get; }

	public static LootObjectItemDescription Toaster { get; }

	public static LootObjectItemDescription StandSilverRing { get; }

	public static LootObjectItemDescription StandGoldenRing { get; }

	public static LootObjectItemDescription StandGoldenRing2 { get; }

	public static LootObjectItemDescription StandGoldenRing3 { get; }

	public static LootObjectItemDescription StandGoldenRing4 { get; }

	public static LootObjectItemDescription StandGoldenRing5 { get; }

	public static LootObjectItemDescription StandEarrings { get; }

	public static LootObjectItemDescription StandSilverEarrings { get; }

	public static LootObjectItemDescription StandGoldenEarrings2 { get; }

	public static LootObjectItemDescription StandGoldenEarrings3 { get; }

	public static LootObjectItemDescription StandGoldenEarrings4 { get; }

	public static LootObjectItemDescription StandGoldenEarrings5 { get; }

	public static LootObjectItemDescription StandWatch1 { get; }

	public static LootObjectItemDescription StandWatch2 { get; }

	public static LootObjectItemDescription StandWatch3 { get; }

	public static LootObjectItemDescription StandWatch4 { get; }

	public static LootObjectItemDescription StandWatch5 { get; }

	public static LootObjectItemDescription StandWatch6 { get; }

	public static LootObjectItemDescription Watch1 { get; }

	public static LootObjectItemDescription Watch2 { get; }

	public static LootObjectItemDescription Watch3 { get; }

	public static LootObjectItemDescription Watch4 { get; }

	public static LootObjectItemDescription Watch5 { get; }

	public static LootObjectItemDescription Watch6 { get; }

	public static LootObjectItemDescription StandNecklace1 { get; }

	public static LootObjectItemDescription StandNecklace2 { get; }

	public static LootObjectItemDescription StandNecklace4 { get; }

	public static LootObjectItemDescription StandNecklace5 { get; }

	public static LootObjectItemDescription StandNecklace6 { get; }

	public static LootObjectItemDescription StandNecklace7 { get; }

	public static LootObjectItemDescription Laptop1 { get; }

	public static LootObjectItemDescription Laptop2 { get; }

	public static LootObjectItemDescription Laptop3 { get; }

	public static LootObjectItemDescription Laptop4 { get; }

	public static LootObjectItemDescription Laptop5 { get; }

	public static LootObjectItemDescription Laptop6 { get; }

	public static LootObjectItemDescription GraphicsCard1 { get; }

	public static LootObjectItemDescription GraphicsCard2 { get; }

	public static LootObjectItemDescription Headphones1 { get; }

	public static LootObjectItemDescription Headphones2 { get; }

	public static LootObjectItemDescription Headphones3 { get; }

	public static LootObjectItemDescription Headphones4 { get; }

	public static LootObjectItemDescription Headphones5 { get; }

	public static LootObjectItemDescription TrashJewelryPouchRing { get; }

	public static LootObjectItemDescription TrashJewelryPouchEarrings { get; }

	public static LootObjectItemDescription TrashJewelryPouchNecklace { get; }

	public static LootObjectItemDescription TrashJewelryPouchWatch { get; }

	public static LootObjectItemDescription TrashAlcoholBox1 { get; }

	public static LootObjectItemDescription TrashAlcoholBox2 { get; }

	public static LootObjectItemDescription TrashAlcoholBox3 { get; }

	public static LootObjectItemDescription TrashElectronicsBoxPhone1 { get; }

	public static LootObjectItemDescription TrashElectronicsBoxPhone2 { get; }

	public static LootObjectItemDescription TrashElectronicsBoxHeadphones1 { get; }

	public static LootObjectItemDescription TrashElectronicsBoxHeadphones2 { get; }

	public static LootObjectItemDescription TrashElectronicsGameConsole1 { get; }

	public static LootObjectItemDescription TrashElectronicsGameConsole2 { get; }

	public static LootObjectItemDescription TrashMedicineBox1 { get; }

	public static LootObjectItemDescription TrashMedicineBox2 { get; }

	public static LootObjectItemDescription TrashMedicineBox3 { get; }

	public static LootObjectItemDescription BustTrashNecklace { get; }

	public static LootObjectItemDescription BustNecklace1 { get; }

	public static LootObjectItemDescription BustNecklace2 { get; }

	public static LootObjectItemDescription BustNecklace4 { get; }

	public static LootObjectItemDescription BustNecklace5 { get; }

	public static LootObjectItemDescription BustNecklace6 { get; }

	public static LootObjectItemDescription BustNecklace7 { get; }

	public static LootObjectItemDescription Camera1 { get; }

	public static LootObjectItemDescription Camera2 { get; }

	public static LootObjectItemDescription Camera3 { get; }

	public static LootObjectItemDescription Figurine1 { get; }

	public static LootObjectItemDescription GoldBar { get; }

	public static LootObjectItemDescription Perfume1 { get; }

	public static LootObjectItemDescription Perfume2 { get; }

	public static LootObjectItemDescription Perfume3 { get; }

	public static LootObjectItemDescription VinylRecord1 { get; }

	public static LootObjectItemDescription VinylRecord2 { get; }

	public static LootObjectItemDescription BundleTrashJewelry { get; }

	public static LootObjectItemDescription BundleHeadphones1 { get; }

	public static LootObjectItemDescription BundleNecklace1 { get; }

	public static LootObjectItemDescription BundleNecklace2 { get; }

	public static LootObjectItemDescription BundleNecklace5 { get; }

	public static LootObjectItemDescription BundleWatch1 { get; }

	public static LootObjectItemDescription BundleWatch2 { get; }

	public static LootObjectItemDescription BundleWatch3 { get; }

	public static LootObjectItemDescription BundlePhone1 { get; }

	public static LootObjectItemDescription BundlePhone2 { get; }

	public static LootObjectItemDescription BundlePhone3 { get; }

	public static LootObjectItemDescription BundleSilverRing { get; }

	public static LootObjectItemDescription BundleGoldenRing { get; }

	public static LootObjectItemDescription BundleEarrings { get; }

	public static LootObjectItemDescription BundleSilverEarrings { get; }

	public static LootObjectItemDescription BundleGoldenEarrings3 { get; }

	public static LootObjectItemDescription BundleCash { get; }

	public static LootObjectItemDescription BundleGemstoneDiamond { get; }

	public static LootObjectItemDescription Drugs { get; }

	public static LootObjectItemDescription PainkillerUncommon { get; }

	public static LootObjectItemDescription PainkillerEpic { get; }

	public static LootObjectItemDescription Afak { get; }

	public static LootObjectItemDescription BulettiSoltempra { get; }

	public static LootObjectItemDescription MuseumSpecialShowcaseExhibit { get; }

	private static LootObjectItemDescription New(string id, InventoryItemDescription itemDescription, int count, int durability, int takeTime, LootObjectCollidersDescription lootObjectColliders, InventoryItemDescription costItemDescription, GrandHeistDescription grandHeistDescription, AchievementDescription stealingAchievementDescription)
	{
		return null;
	}
}
