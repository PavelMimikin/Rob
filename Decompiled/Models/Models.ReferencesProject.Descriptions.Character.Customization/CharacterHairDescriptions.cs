using Framework.Replication.Enum;
using Models.References.Character.Customizer;

namespace Models.ReferencesProject.Descriptions.Character.Customization;

public static class CharacterHairDescriptions
{
	private static readonly Enum<CharacterHairDescription> _enum;

	public static ReadOnlyEnum<CharacterHairDescription> Enum => null;

	public static CharacterHairDescription NoHair { get; }

	public static CharacterHairDescription BaldBuzzCut { get; }

	public static CharacterHairDescription BaldRecedingBuzzCut { get; }

	public static CharacterHairDescription BaldStar { get; }

	public static CharacterHairDescription BaldTribal { get; }

	public static CharacterHairDescription HairBaldingCombOver { get; }

	public static CharacterHairDescription HairClassicSlickBack { get; }

	public static CharacterHairDescription HairMopTop { get; }

	public static CharacterHairDescription HairUndercutSlickBack { get; }

	public static CharacterHairDescription HairMohawk { get; }

	public static CharacterHairDescription HairUndercutTopKnot { get; }

	public static CharacterHairDescription HairSlickedBackMiddlePart { get; }

	private static CharacterHairDescription New(string id, bool isHidden, bool noHair = false)
	{
		return null;
	}
}
