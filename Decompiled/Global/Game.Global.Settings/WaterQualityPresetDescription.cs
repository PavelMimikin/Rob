using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Global.Settings;

public class WaterQualityPresetDescription : EnumItem
{
	private static readonly Enum<WaterQualityPresetDescription> _enum;

	public static ReadOnlyEnum<WaterQualityPresetDescription> Enum => null;

	public static WaterQualityPresetDescription Minimum { get; }

	public static WaterQualityPresetDescription Low { get; }

	public static WaterQualityPresetDescription Medium { get; }

	public static WaterQualityPresetDescription High { get; }

	public static WaterQualityPresetDescription Maximum { get; }

	private WaterQualityPresetDescription(string id)
		: base(null, 0)
	{
	}
}
