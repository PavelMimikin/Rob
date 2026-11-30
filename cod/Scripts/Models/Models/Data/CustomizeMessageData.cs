using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Models.CustomizationModel;
using Models.References.Character.Customizer;
using Models.References.Tattoo;

namespace Models.Data
{
	public class CustomizeMessageData : CompositeData
	{
		private readonly IPrimitiveData<CharacterSexDescription> _sex;

		private readonly IPrimitiveData<CharacterBeardDescription> _beard;

		private readonly IPrimitiveData<CharacterBodyDescription> _body;

		private readonly IPrimitiveData<CharacterHairDescription> _hair;

		private readonly IPrimitiveData<CharacterHeadDescription> _head;

		private readonly IPrimitiveData<CharacterHairColorDescription> _hairColor;

		private readonly IPrimitiveData<CharacterHairColorDescription> _hairExtraColor;

		private readonly IPrimitiveData<CharacterHairColorDescription> _eyebrowsColor;

		private readonly IPrimitiveData<CharacterHairColorDescription> _beardColor;

		private readonly IPrimitiveData<CharacterHairColorDescription> _beardExtraColor;

		private readonly IPrimitiveData<CharacterSkinColorDescription> _skinColor;

		private readonly IPrimitiveData<CharacterBagDescription> _bag;

		private readonly IPrimitiveData<CharacterMaskDescription> _mask;

		private readonly IPrimitiveData<CharacterEyeColorDescription> _eyeColor;

		private readonly IPrimitiveData<CharacterMarkDescription> _mark;

		private readonly IPrimitiveData<CharacterKeychainDescription> _keychain;

		private readonly IPrimitiveData<TattooDescription> _tattoo;

		private readonly IPrimitiveData<CharacterFBodyDescription> _fBody;

		private readonly IPrimitiveData<CharacterFHairDescription> _fHair;

		private readonly IPrimitiveData<CharacterFHeadDescription> _fHead;

		private readonly IPrimitiveData<CharacterHairColorDescription> _fHairColor;

		private readonly IPrimitiveData<CharacterHairColorDescription> _fHairExtraColor;

		private readonly IPrimitiveData<CharacterHairColorDescription> _fEyebrowsColor;

		private readonly IPrimitiveData<CharacterSkinColorDescription> _fSkinColor;

		private readonly IPrimitiveData<CharacterBagDescription> _fBag;

		private readonly IPrimitiveData<CharacterMaskDescription> _fMask;

		private readonly IPrimitiveData<CharacterEyeColorDescription> _fEyeColor;

		private readonly IPrimitiveData<CharacterFMakeupDescription> _fMakeup;

		private readonly IPrimitiveData<CharacterFMakeupEyeColorDescription> _fMakeupEyeColor;

		private readonly IPrimitiveData<CharacterFMakeupLipColorDescription> _fMakeupLipColor;

		private readonly IPrimitiveData<CharacterFMarkDescription> _fMark;

		private readonly IPrimitiveData<CharacterKeychainDescription> _fKeychain;

		private readonly IPrimitiveData<TattooDescription> _fTattoo;

		public void Set(CharacterSexDescription sex, CharacterBeardDescription beard, CharacterBodyDescription body, CharacterHairDescription hair, CharacterHeadDescription head, CharacterHairColorDescription hairColor, CharacterHairColorDescription hairExtraColor, CharacterHairColorDescription eyebrowsColor, CharacterHairColorDescription beardColor, CharacterHairColorDescription beardExtraColor, CharacterSkinColorDescription skinColor, CharacterBagDescription bag, CharacterMaskDescription mask, CharacterEyeColorDescription eyeColor, CharacterMarkDescription mark, CharacterKeychainDescription keychain, TattooDescription tattoo, CharacterFBodyDescription fBody, CharacterFHairDescription fHair, CharacterFHeadDescription fHead, CharacterHairColorDescription fHairColor, CharacterHairColorDescription fHairExtraColor, CharacterHairColorDescription fEyebrowsColor, CharacterSkinColorDescription fSkinColor, CharacterBagDescription fBag, CharacterMaskDescription fMask, CharacterEyeColorDescription fEyeColor, CharacterFMakeupDescription fMakeup, CharacterFMakeupEyeColorDescription fMakeupEyeColor, CharacterFMakeupLipColorDescription fMakeupLipColor, CharacterFMarkDescription fMark, CharacterKeychainDescription fKeychain, TattooDescription fTattoo)
		{
		}

		public CustomizationInfo GetCustomizationInfo()
		{
			return null;
		}
	}
}
