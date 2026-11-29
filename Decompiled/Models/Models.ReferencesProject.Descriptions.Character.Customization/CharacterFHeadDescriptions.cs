using Framework.Replication.Enum;
using Models.References.Character.Customizer;

namespace Models.ReferencesProject.Descriptions.Character.Customization;

public static class CharacterFHeadDescriptions
{
	private static readonly Enum<CharacterFHeadDescription> _enum;

	public static ReadOnlyEnum<CharacterFHeadDescription> Enum => null;

	public static CharacterFHeadDescription Head1 { get; }

	public static CharacterFHeadDescription Head2 { get; }

	public static CharacterFHeadDescription Head3 { get; }

	public static CharacterFHeadDescription Head4 { get; }

	public static CharacterFHeadDescription Head5 { get; }

	public static CharacterFHeadDescription Head6 { get; }

	public static CharacterFHeadDescription Head7 { get; }

	private static CharacterFHeadDescription New(string id, bool isHidden)
	{
		return null;
	}
}
