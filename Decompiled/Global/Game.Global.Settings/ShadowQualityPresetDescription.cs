using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Global.Settings;

public class ShadowQualityPresetDescription : EnumItem
{
	private static readonly Enum<ShadowQualityPresetDescription> _enum;

	public static ReadOnlyEnum<ShadowQualityPresetDescription> Enum => null;

	public static ShadowQualityPresetDescription Disabled { get; }

	public static ShadowQualityPresetDescription Low { get; }

	public static ShadowQualityPresetDescription Medium { get; }

	public static ShadowQualityPresetDescription High { get; }

	public static ShadowQualityPresetDescription Maximum { get; }

	private ShadowQualityPresetDescription(string id)
		: base(null, 0)
	{
	}
}
