using Framework.Replication.Enum;
using Models.References.Character.Customizer;

namespace Models.ReferencesProject.Descriptions.Character.Customization;

public static class CharacterHeadDescriptions
{
	private static readonly Enum<CharacterHeadDescription> _enum;

	public static ReadOnlyEnum<CharacterHeadDescription> Enum => null;

	public static CharacterHeadDescription Head1 { get; }

	public static CharacterHeadDescription Head2 { get; }

	public static CharacterHeadDescription Head3 { get; }

	public static CharacterHeadDescription Head4 { get; }

	public static CharacterHeadDescription Head5 { get; }

	public static CharacterHeadDescription Head6 { get; }

	public static CharacterHeadDescription Head7 { get; }

	public static CharacterHeadDescription Head8 { get; }

	private static CharacterHeadDescription New(string id, bool isHidden)
	{
		return null;
	}
}
