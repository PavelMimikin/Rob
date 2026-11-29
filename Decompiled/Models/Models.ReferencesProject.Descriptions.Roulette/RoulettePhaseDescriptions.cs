using Framework.Replication.Enum;
using Models.References.Roulette;

namespace Models.ReferencesProject.Descriptions.Roulette;

public static class RoulettePhaseDescriptions
{
	private static readonly Enum<RoulettePhaseDescription> _enum;

	public static ReadOnlyEnum<RoulettePhaseDescription> Enum => null;

	public static RoulettePhaseDescription BetsPhase { get; }

	public static RoulettePhaseDescription RollingPhase { get; }

	public static RoulettePhaseDescription DollyPhase { get; }

	public static RoulettePhaseDescription RewardPhase { get; }

	private static RoulettePhaseDescription New(string id, long duration)
	{
		return null;
	}
}
