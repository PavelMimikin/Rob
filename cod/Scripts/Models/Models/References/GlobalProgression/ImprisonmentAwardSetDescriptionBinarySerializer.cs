using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Tattoo;
using Models.References.Weapon;

namespace Models.References.GlobalProgression
{
	public static class ImprisonmentAwardSetDescriptionBinarySerializer
	{
		public static void WriteImprisonmentAwardSetDescription(this IBinaryWriteStream stream0, ImprisonmentAwardSetDescription value)
		{
		}

		public static bool TryReadImprisonmentAwardSetDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CarDescription> CarDescriptionEnum, ReadOnlyEnum<CharacterBagDescription> CharacterBagDescriptionEnum, ReadOnlyEnum<CharacterBodyDescription> CharacterBodyDescriptionEnum, ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodyDescriptionEnum, ReadOnlyEnum<CharacterKeychainDescription> CharacterKeychainDescriptionEnum, ReadOnlyEnum<CharacterMaskDescription> CharacterMaskDescriptionEnum, ReadOnlyEnum<EmotionDescription> EmotionDescriptionEnum, ReadOnlyEnum<HelicopterDescription> HelicopterDescriptionEnum, ReadOnlyEnum<TattooDescription> TattooDescriptionEnum, ReadOnlyEnum<WeaponSkinDescription> WeaponSkinDescriptionEnum, out ImprisonmentAwardSetDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
