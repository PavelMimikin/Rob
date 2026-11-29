using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Character.Customizer;

public class CharacterSexDescription : EnumItem
{
	private static readonly Enum<CharacterSexDescription> _enum;

	public static ReadOnlyEnum<CharacterSexDescription> Enum => null;

	public static CharacterSexDescription Male { get; }

	public static CharacterSexDescription Female { get; }

	public CharacterSexDescription(string id)
		: base(null, 0)
	{
	}
}
