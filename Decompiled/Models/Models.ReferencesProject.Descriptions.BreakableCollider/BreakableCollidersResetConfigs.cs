using Framework.Replication.Enum;
using Models.References.BreakableCollider;

namespace Models.ReferencesProject.Descriptions.BreakableCollider;

public static class BreakableCollidersResetConfigs
{
	private static readonly Enum<BreakableCollidersResetConfig> _enum;

	public static ReadOnlyEnum<BreakableCollidersResetConfig> Enum => null;

	public static BreakableCollidersResetConfig DefaultCity { get; }

	public static BreakableCollidersResetConfig DefaultDesert { get; }

	public static BreakableCollidersResetConfig DefaultPrison { get; }

	public static BreakableCollidersResetConfig PerformanceCity { get; }

	public static BreakableCollidersResetConfig PerformanceDesert { get; }

	public static BreakableCollidersResetConfig PerformancePrison { get; }

	private static BreakableCollidersResetConfig New(string id, long resetTime, long prolongResetTime)
	{
		return null;
	}
}
