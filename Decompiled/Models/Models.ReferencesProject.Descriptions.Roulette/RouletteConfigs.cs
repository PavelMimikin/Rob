using System.Collections.Generic;
using Models.References.Roulette;

namespace Models.ReferencesProject.Descriptions.Roulette;

public static class RouletteConfigs
{
	public static RouletteConfig Default { get; }

	private static RouletteConfig New(int maxBetAmount, int maxRewardAmount, int clientNotificationThreshold, IReadOnlyList<RouletteChipDescription> chipOrderToConvert, RoulettePhaseDescription betPhase, RoulettePhaseDescription rollPhase, RoulettePhaseDescription dollyPhase, RoulettePhaseDescription rewardPhase)
	{
		return null;
	}
}
