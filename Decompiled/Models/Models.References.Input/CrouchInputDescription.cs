using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Input;

public class CrouchInputDescription : EnumItem
{
	private static readonly Enum<CrouchInputDescription> _enum;

	public static ReadOnlyEnum<CrouchInputDescription> Enum => null;

	public static CrouchInputDescription Enable { get; }

	public static CrouchInputDescription Disable { get; }

	private CrouchInputDescription(string id)
		: base(null, 0)
	{
	}
}
