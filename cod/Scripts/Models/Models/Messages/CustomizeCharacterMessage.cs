using Framework.Ecs.Message;
using Models.Data;
using Models.Models.CustomizationModel;
using Models.References.Character.Customizer;
using Models.References.Tattoo;

namespace Models.Messages
{
	public class CustomizeCharacterMessage : Message
	{
		private readonly CustomizeMessageData _customizeMessageData;

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CustomizeCharacterMessage(CharacterSexDescription sex, CharacterBeardDescription beard, CharacterBodyDescription body, CharacterHairDescription hair, CharacterHeadDescription head, CharacterHairColorDescription hairColor, CharacterHairColorDescription hairExtraColor, CharacterHairColorDescription eyebrowsColor, CharacterHairColorDescription beardColor, CharacterHairColorDescription beardExtraColor, CharacterSkinColorDescription skinColor, CharacterBagDescription bag, CharacterMaskDescription mask, CharacterEyeColorDescription eyeColor, CharacterMarkDescription mark, CharacterKeychainDescription keychain, TattooDescription tattoo, CharacterFBodyDescription fBody, CharacterFHairDescription fHair, CharacterFHeadDescription fHead, CharacterHairColorDescription fHairColor, CharacterHairColorDescription fHairExtraColor, CharacterHairColorDescription fEyebrowsColor, CharacterSkinColorDescription fSkinColor, CharacterBagDescription fBag, CharacterMaskDescription fMask, CharacterEyeColorDescription fEyeColor, CharacterFMakeupDescription fMakeup, CharacterFMakeupEyeColorDescription fMakeupEyeColor, CharacterFMakeupLipColorDescription fMakeupLipColor, CharacterFMarkDescription fMark, CharacterKeychainDescription fKeychain, TattooDescription fTattoo)
		{
		}

		public CustomizeCharacterMessage()
		{
		}

		public CustomizationInfo CustomizationInfo()
		{
			return null;
		}
	}
}
