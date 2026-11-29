using Framework.Replication.Enum;
using Models.References.Character.Customizer;

namespace Models.ReferencesProject.Descriptions.Character.Customization;

public static class CharacterBeardDescriptions
{
	private static readonly Enum<CharacterBeardDescription> _enum;

	public static ReadOnlyEnum<CharacterBeardDescription> Enum => null;

	public static CharacterBeardDescription NoBeard { get; }

	public static CharacterBeardDescription BeardBristle { get; }

	public static CharacterBeardDescription BeardFullBeard { get; }

	public static CharacterBeardDescription BeardHorseshoe { get; }

	public static CharacterBeardDescription BeardAnchor { get; }

	public static CharacterBeardDescription BeardCircle { get; }

	public static CharacterBeardDescription BeardChevronMustache { get; }

	public static CharacterBeardDescription BeardEnglishMustache { get; }

	private static CharacterBeardDescription New(string id, CharacterSexDescription sexDescription, bool isHidden, bool noBeard = false)
	{
		return null;
	}
}
