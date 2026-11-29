using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Character;

public class CharacterControllerStateDescription : EnumItem
{
	private static readonly Enum<CharacterControllerStateDescription> _enum;

	public static ReadOnlyEnum<CharacterControllerStateDescription> Enum => null;

	public static CharacterControllerStateDescription Disabled { get; }

	public static CharacterControllerStateDescription Falling { get; }

	public static CharacterControllerStateDescription Grounded { get; }

	public static CharacterControllerStateDescription Rising { get; }

	public static CharacterControllerStateDescription Swimming { get; }

	private CharacterControllerStateDescription(string id)
		: base(null, 0)
	{
	}
}
