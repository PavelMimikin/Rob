using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Input;

public class LeftShoulderViewInputDescription : EnumItem
{
	private static readonly Enum<LeftShoulderViewInputDescription> _enum;

	public static ReadOnlyEnum<LeftShoulderViewInputDescription> Enum => null;

	public static LeftShoulderViewInputDescription Enable { get; }

	public static LeftShoulderViewInputDescription Disable { get; }

	private LeftShoulderViewInputDescription(string id)
		: base(null, 0)
	{
	}
}
