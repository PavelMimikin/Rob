using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;

namespace Models.References.Achievement
{
	public static class AchievementDescriptionBinarySerializer
	{
		public static void WriteAchievementDescription(this IBinaryWriteStream stream0, AchievementDescription value)
		{
		}

		public static bool TryReadAchievementDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CarDescription> CarDescriptionEnum, ReadOnlyEnum<CharacterBagDescription> CharacterBagDescriptionEnum, ReadOnlyEnum<CharacterBodyDescription> CharacterBodyDescriptionEnum, ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodyDescriptionEnum, ReadOnlyEnum<CharacterKeychainDescription> CharacterKeychainDescriptionEnum, ReadOnlyEnum<CharacterMaskDescription> CharacterMaskDescriptionEnum, ReadOnlyEnum<EmotionDescription> EmotionDescriptionEnum, ReadOnlyEnum<HelicopterDescription> HelicopterDescriptionEnum, ReadOnlyEnum<WeaponSkinDescription> WeaponSkinDescriptionEnum, out AchievementDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CarDescription> CarDescriptionEnum, out Lazy<IReadOnlyList<CarDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<HelicopterDescription> HelicopterDescriptionEnum, out Lazy<IReadOnlyList<HelicopterDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<WeaponSkinDescription> WeaponSkinDescriptionEnum, out Lazy<IReadOnlyList<WeaponSkinDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<EmotionDescription> EmotionDescriptionEnum, out Lazy<IReadOnlyList<EmotionDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CharacterBodyDescription> CharacterBodyDescriptionEnum, out Lazy<IReadOnlyList<CharacterBodyDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodyDescriptionEnum, out Lazy<IReadOnlyList<CharacterFBodyDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CharacterBagDescription> CharacterBagDescriptionEnum, out Lazy<IReadOnlyList<CharacterBagDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CharacterMaskDescription> CharacterMaskDescriptionEnum, out Lazy<IReadOnlyList<CharacterMaskDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CharacterKeychainDescription> CharacterKeychainDescriptionEnum, out Lazy<IReadOnlyList<CharacterKeychainDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
