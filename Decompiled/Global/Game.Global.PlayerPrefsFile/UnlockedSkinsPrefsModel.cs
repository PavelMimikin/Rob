using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;

namespace Game.Global.PlayerPrefsFile;

public class UnlockedSkinsPrefsModel
{
	private readonly UnlockedSkinsData _data;

	public UnlockedSkinsCategoryPrefsModel<CharacterBodyDescription> Bodies { get; }

	public UnlockedSkinsCategoryPrefsModel<CharacterFBodyDescription> FBodies { get; }

	public UnlockedSkinsCategoryPrefsModel<CharacterMaskDescription> Masks { get; }

	public UnlockedSkinsCategoryPrefsModel<CharacterBagDescription> Bags { get; }

	public UnlockedSkinsCategoryPrefsModel<CharacterKeychainDescription> Keychains { get; }

	public UnlockedSkinsCategoryPrefsModel<EmotionDescription> Emotions { get; }

	public UnlockedSkinsCategoryPrefsModel<CarDescription> Cars { get; }

	public UnlockedSkinsCategoryPrefsModel<HelicopterDescription> Helicopters { get; }

	public UnlockedSkinsCategoryPrefsModel<WeaponSkinDescription> WeaponSkins { get; }

	public int CountCharacterBodies => 0;

	public int CountCharacterFBodies => 0;

	public int CountCharacterBags => 0;

	public int CountCharacterMasks => 0;

	public int CountCharacterKeychains => 0;

	public int CountEmotions => 0;

	public int CountCars => 0;

	public int CountHelicopters => 0;

	public int CountWeaponSkins => 0;

	public int CountCharacterWithEmotions => 0;

	public int CountVehicles => 0;

	public int CountAllSkins => 0;

	public UnlockedSkinsPrefsModel(UnlockedSkinsData data)
	{
	}
}
