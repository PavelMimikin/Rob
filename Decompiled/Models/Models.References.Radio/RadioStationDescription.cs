using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Radio;

public class RadioStationDescription : EnumItem
{
	private static readonly Enum<RadioStationDescription> _enum;

	public static ReadOnlyEnum<RadioStationDescription> Enum => null;

	public static RadioStationDescription Station0 { get; }

	public static RadioStationDescription Station1 { get; }

	private RadioStationDescription(string id)
		: base(null, 0)
	{
	}
}
