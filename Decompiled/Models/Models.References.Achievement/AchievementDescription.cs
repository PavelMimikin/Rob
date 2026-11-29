using System;
using System.Collections.Generic;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Achievement;

[BinarySerializable]
public class AchievementDescription : MyEnumItem
{
	public int AmountRequired { get; }

	public bool DiscardedOnRealmLeave { get; }

	public bool IsSharedWithPartyMembers { get; }

	public Lazy<IReadOnlyList<CarDescription>> LazyCarRewards { get; }

	public IReadOnlyList<CarDescription> CarRewards => null;

	public Lazy<IReadOnlyList<HelicopterDescription>> LazyHelicopterRewards { get; }

	public IReadOnlyList<HelicopterDescription> HelicopterRewards => null;

	public Lazy<IReadOnlyList<WeaponSkinDescription>> LazyWeaponSkinRewards { get; }

	public IReadOnlyList<WeaponSkinDescription> WeaponSkinRewards => null;

	public Lazy<IReadOnlyList<EmotionDescription>> LazyEmotionRewards { get; }

	public IReadOnlyList<EmotionDescription> EmotionRewards => null;

	public Lazy<IReadOnlyList<CharacterBodyDescription>> LazyBodyRewards { get; }

	public IReadOnlyList<CharacterBodyDescription> BodyRewards => null;

	public Lazy<IReadOnlyList<CharacterFBodyDescription>> LazyFBodyRewards { get; }

	public IReadOnlyList<CharacterFBodyDescription> FBodyRewards => null;

	public Lazy<IReadOnlyList<CharacterBagDescription>> LazyBagRewards { get; }

	public IReadOnlyList<CharacterBagDescription> BagRewards => null;

	public Lazy<IReadOnlyList<CharacterMaskDescription>> LazyMaskRewards { get; }

	public IReadOnlyList<CharacterMaskDescription> MaskRewards => null;

	public Lazy<IReadOnlyList<CharacterKeychainDescription>> LazyKeychainRewards { get; }

	public IReadOnlyList<CharacterKeychainDescription> KeychainRewards => null;

	public AchievementDescription(string id, int index, int amountRequired, bool discardedOnRealmLeave, bool isSharedWithPartyMembers, Lazy<IReadOnlyList<CarDescription>> lazyCarRewards, Lazy<IReadOnlyList<HelicopterDescription>> lazyHelicopterRewards, Lazy<IReadOnlyList<WeaponSkinDescription>> lazyWeaponSkinRewards, Lazy<IReadOnlyList<EmotionDescription>> lazyEmotionRewards, Lazy<IReadOnlyList<CharacterBodyDescription>> lazyBodyRewards, Lazy<IReadOnlyList<CharacterFBodyDescription>> lazyFBodyRewards, Lazy<IReadOnlyList<CharacterBagDescription>> lazyBagRewards, Lazy<IReadOnlyList<CharacterMaskDescription>> lazyMaskRewards, Lazy<IReadOnlyList<CharacterKeychainDescription>> lazyKeychainRewards)
		: base(null, 0)
	{
	}
}
