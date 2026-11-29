using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Surrender;

public class SurrenderInputDescription : EnumItem
{
	private static readonly Enum<SurrenderInputDescription> _enum;

	public static ReadOnlyEnum<SurrenderInputDescription> Enum => null;

	public static SurrenderInputDescription Start { get; }

	public static SurrenderInputDescription Stop { get; }

	private SurrenderInputDescription(string id)
		: base(null, 0)
	{
	}
}
