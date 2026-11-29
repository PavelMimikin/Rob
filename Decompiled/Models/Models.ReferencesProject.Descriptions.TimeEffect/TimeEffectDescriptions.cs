using Framework.Replication.Enum;
using Models.References.TimeEffect;

namespace Models.ReferencesProject.Descriptions.TimeEffect;

public static class TimeEffectDescriptions
{
	private static readonly Enum<TimeEffectDescription> _enum;

	public static ReadOnlyEnum<TimeEffectDescription> Enum => null;

	public static TimeEffectDescription Heal0 { get; }

	public static TimeEffectDescription Heal1 { get; }

	private static TimeEffectDescription New(string id, TimeEffectTypeDescription type, long period, int ticksCount, int health)
	{
		return null;
	}
}
