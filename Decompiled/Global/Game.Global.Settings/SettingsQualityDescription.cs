using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Global.Settings;

public class SettingsQualityDescription : EnumItem
{
	private static readonly Enum<SettingsQualityDescription> _enum;

	public static ReadOnlyEnum<SettingsQualityDescription> Enum => null;

	public static SettingsQualityDescription Minimum { get; }

	public static SettingsQualityDescription Low { get; }

	public static SettingsQualityDescription Middle { get; }

	public static SettingsQualityDescription High { get; }

	public static SettingsQualityDescription Ultra { get; }

	public static SettingsQualityDescription Custom { get; }

	private SettingsQualityDescription(string id)
		: base(null, 0)
	{
	}
}
