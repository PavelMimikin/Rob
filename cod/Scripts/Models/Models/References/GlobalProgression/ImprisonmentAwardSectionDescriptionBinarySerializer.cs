using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;

namespace Models.References.GlobalProgression
{
	public static class ImprisonmentAwardSectionDescriptionBinarySerializer
	{
		public static void WriteImprisonmentAwardSectionDescription(this IBinaryWriteStream stream0, ImprisonmentAwardSectionDescription value)
		{
		}

		public static bool TryReadImprisonmentAwardSectionDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CarDescription> CarDescriptionEnum, ReadOnlyEnum<CharacterBagDescription> CharacterBagDescriptionEnum, ReadOnlyEnum<CharacterBodyDescription> CharacterBodyDescriptionEnum, ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodyDescriptionEnum, ReadOnlyEnum<CharacterKeychainDescription> CharacterKeychainDescriptionEnum, ReadOnlyEnum<CharacterMaskDescription> CharacterMaskDescriptionEnum, ReadOnlyEnum<EmotionDescription> EmotionDescriptionEnum, ReadOnlyEnum<HelicopterDescription> HelicopterDescriptionEnum, ReadOnlyEnum<WeaponSkinDescription> WeaponSkinDescriptionEnum, out ImprisonmentAwardSectionDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
