using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Global.Settings;

public class GrassVisibleDistanceDescription : EnumItem
{
	private static readonly Enum<GrassVisibleDistanceDescription> _enum;

	public static ReadOnlyEnum<GrassVisibleDistanceDescription> Enum => null;

	public float Distance { get; }

	public static GrassVisibleDistanceDescription Low { get; }

	public static GrassVisibleDistanceDescription Medium { get; }

	public static GrassVisibleDistanceDescription High { get; }

	private GrassVisibleDistanceDescription(string id, float distance)
		: base(null, 0)
	{
	}
}
