using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References;

public class AimStateDescription : EnumItem
{
	private static readonly Enum<AimStateDescription> _enum;

	public static ReadOnlyEnum<AimStateDescription> Enum => null;

	public static AimStateDescription Entering { get; }

	public static AimStateDescription Exiting { get; }

	private AimStateDescription(string id)
		: base(null, 0)
	{
	}
}
