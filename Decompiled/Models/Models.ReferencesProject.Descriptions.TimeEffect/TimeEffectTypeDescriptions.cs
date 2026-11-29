using Framework.Replication.Enum;
using Models.References.TimeEffect;

namespace Models.ReferencesProject.Descriptions.TimeEffect;

public static class TimeEffectTypeDescriptions
{
	private static readonly Enum<TimeEffectTypeDescription> _enum;

	public static ReadOnlyEnum<TimeEffectTypeDescription> Enum => null;

	public static TimeEffectTypeDescription Heal { get; }

	private static TimeEffectTypeDescription New(string id)
	{
		return null;
	}
}
