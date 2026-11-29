using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.VigilantNpc;

public class VigilantNpcStateDescription : EnumItem
{
	private static readonly Enum<VigilantNpcStateDescription> _enum;

	public static ReadOnlyEnum<VigilantNpcStateDescription> Enum => null;

	public bool IsInteractAvailable { get; }

	public static VigilantNpcStateDescription Idle { get; }

	public static VigilantNpcStateDescription Detect { get; }

	public static VigilantNpcStateDescription AlarmToCall { get; }

	public static VigilantNpcStateDescription AlarmToDetect { get; }

	public static VigilantNpcStateDescription Call { get; }

	public static VigilantNpcStateDescription HandsUp { get; }

	public static VigilantNpcStateDescription Dead { get; }

	private VigilantNpcStateDescription(string id, bool isInteractAvailable)
		: base(null, 0)
	{
	}
}
