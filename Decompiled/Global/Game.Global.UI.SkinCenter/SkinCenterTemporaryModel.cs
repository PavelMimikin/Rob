using Game.Global.PlayerPrefsFile;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.UI.Models;
using Models.References.Car;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;
using Models.Utils.Collections;

namespace Game.Global.UI.SkinCenter;

public class SkinCenterTemporaryModel
{
	public CharacterTemporaryModel Character { get; }

	public CharacterTemporaryVersionModel CharacterVersion { get; }

	public ReadOnlyDictionaryNonAlloc<CharacterTabDescription, ITemporaryIdentified> CharacterSkins { get; }

	public ReadOnlyDictionaryNonAlloc<CharacterColorTabDescription, ITemporaryIdentified> CharacterColors { get; }

	public ReadOnlyDictionaryNonAlloc<CarSlotDescription, TemporaryEnumValue<CarDescription>> CarSkins { get; }

	public ReadOnlyDictionaryNonAlloc<HelicopterSlotDescription, TemporaryEnumValue<HelicopterDescription>> HelicopterSkins { get; }

	public ReadOnlyDictionaryNonAlloc<EmotionSlotDescription, TemporaryEnumValue<EmotionDescription>> Emotions { get; }

	public ReadOnlyDictionaryNonAlloc<WeaponBaseDescription, TemporaryEnumValue<WeaponSkinDescription>> WeaponSkins { get; }

	public SkinCenterTemporaryModel(SkinCenterModel skinCenterModel, UnlockedSkinsPrefsModel unlockedSkinsPrefsModel)
	{
	}

	public bool HasChanges()
	{
		return false;
	}

	public bool HasVehicleChanges()
	{
		return false;
	}

	public bool HasCarChanges()
	{
		return false;
	}

	public bool HasHelicopterChanges()
	{
		return false;
	}

	public bool HasCharacterChanges()
	{
		return false;
	}

	public bool HasEmotionsChanges()
	{
		return false;
	}

	public bool HasWeaponChanges()
	{
		return false;
	}

	public void RejectCanNotApplyValues()
	{
	}
}
