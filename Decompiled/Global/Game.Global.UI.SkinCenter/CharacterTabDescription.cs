using System.Collections.Generic;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.References.Character.Customizer;

namespace Game.Global.UI.SkinCenter;

public class CharacterTabDescription : EnumItem
{
	private static readonly Enum<CharacterTabDescription> _enum;

	public static readonly CharacterTabDescription Head;

	public static readonly CharacterTabDescription Hair;

	public static readonly CharacterTabDescription Beard;

	public static readonly CharacterTabDescription Mark;

	public static readonly CharacterTabDescription Tattoo;

	public static readonly CharacterTabDescription Body;

	public static readonly CharacterTabDescription Mask;

	public static readonly CharacterTabDescription Bag;

	public static readonly CharacterTabDescription Keychain;

	public static readonly CharacterTabDescription FHead;

	public static readonly CharacterTabDescription FHair;

	public static readonly CharacterTabDescription FMakeup;

	public static readonly CharacterTabDescription FMark;

	public static readonly CharacterTabDescription FTattoo;

	public static readonly CharacterTabDescription FBody;

	public static readonly CharacterTabDescription FMask;

	public static readonly CharacterTabDescription FBag;

	public static readonly CharacterTabDescription FKeychain;

	public static readonly Dictionary<CharacterTabDescription, CharacterTabDescription> GenderPairs;

	public static ReadOnlyEnum<CharacterTabDescription> Enum => null;

	public SkinCenterCharacterType Type { get; }

	public CharacterSexDescription SexDescription { get; }

	public SkinCenterCameraType CameraType { get; }

	public bool HasInfoView { get; }

	public CharacterColorTabDescription PrimaryColor { get; }

	public CharacterColorTabDescription SecondaryColor { get; }

	public CharacterColorTabDescription TertiaryColor { get; }

	public bool HasColor => false;

	private CharacterTabDescription(string id, SkinCenterCharacterType type, CharacterSexDescription sexDescription, SkinCenterCameraType cameraType, bool hasInfoView, CharacterColorTabDescription primaryColor = null, CharacterColorTabDescription secondaryColor = null, CharacterColorTabDescription tertiaryColor = null)
		: base(null, 0)
	{
	}
}
