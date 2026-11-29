using Framework.Replication.Enum;
using Models.References.Character.Customizer;

namespace Models.ReferencesProject.Descriptions.Character.Customization;

public static class CharacterFHairDescriptions
{
	private static readonly Enum<CharacterFHairDescription> _enum;

	public static ReadOnlyEnum<CharacterFHairDescription> Enum => null;

	public static CharacterFHairDescription NoHair { get; }

	public static CharacterFHairDescription BaldBuzzCut { get; }

	public static CharacterFHairDescription HairPixieLong { get; }

	public static CharacterFHairDescription HairBob { get; }

	public static CharacterFHairDescription HairSlickBack { get; }

	public static CharacterFHairDescription HairWolfcutShort { get; }

	public static CharacterFHairDescription HairSlickBackBun { get; }

	public static CharacterFHairDescription HairMohawk { get; }

	private static CharacterFHairDescription New(string id, bool isHidden, bool noHair = false)
	{
		return null;
	}
}
