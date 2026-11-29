using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Global.Settings;

public class GrassQualityPresetDescription : EnumItem
{
	private static readonly Enum<GrassQualityPresetDescription> _enum;

	private static readonly Enum<GrassQualityPresetDescription> _enumWithoutDisabled;

	public static ReadOnlyEnum<GrassQualityPresetDescription> Enum => null;

	public static ReadOnlyEnum<GrassQualityPresetDescription> EnumWithoutDisabled => null;

	public static GrassQualityPresetDescription Low { get; }

	public static GrassQualityPresetDescription Medium { get; }

	public static GrassQualityPresetDescription High { get; }

	public static GrassQualityPresetDescription Maximum { get; }

	public static GrassQualityPresetDescription Disabled { get; }

	private GrassQualityPresetDescription(string id)
		: base(null, 0)
	{
	}
}
