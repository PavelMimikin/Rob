using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Input;

public class SprintInputDescription : EnumItem
{
	private static readonly Enum<SprintInputDescription> _enum;

	public static ReadOnlyEnum<SprintInputDescription> Enum => null;

	public static SprintInputDescription Enable { get; }

	public static SprintInputDescription Disable { get; }

	private SprintInputDescription(string id)
		: base(null, 0)
	{
	}
}
