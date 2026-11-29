using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.KinematicObject;

public class KinematicObjectMovementStateDescription : EnumItem
{
	private static readonly Enum<KinematicObjectMovementStateDescription> _enum;

	public static ReadOnlyEnum<KinematicObjectMovementStateDescription> Enum => null;

	public static KinematicObjectMovementStateDescription Point1 { get; }

	public static KinematicObjectMovementStateDescription Point2 { get; }

	private KinematicObjectMovementStateDescription(string id)
		: base(null, 0)
	{
	}
}
