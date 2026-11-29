using System;
using System.Collections.Generic;
using References.Attributes;

namespace Models.References.Roulette;

[BinarySerializable]
public class RouletteConfig
{
	public const int NoWinningNumber = -1;

	public const int MaxWinningNumber = 36;

	public int MaxBetAmount { get; }

	public int MaxRewardAmount { get; }

	public int ClientNotificationThreshold { get; }

	public Lazy<IReadOnlyList<RouletteChipDescription>> LazyChipOrderToConvert { get; }

	public IReadOnlyList<RouletteChipDescription> ChipOrderToConvert => null;

	public Func<RoulettePhaseDescription> BetPhaseFunc { get; }

	public RoulettePhaseDescription BetPhase => null;

	public Func<RoulettePhaseDescription> RollPhaseFunc { get; }

	public RoulettePhaseDescription RollPhase => null;

	public Func<RoulettePhaseDescription> DollyPhaseFunc { get; }

	public RoulettePhaseDescription DollyPhase => null;

	public Func<RoulettePhaseDescription> RewardPhaseFunc { get; }

	public RoulettePhaseDescription RewardPhase => null;

	public RouletteConfig(int maxBetAmount, int maxRewardAmount, int clientNotificationThreshold, Lazy<IReadOnlyList<RouletteChipDescription>> lazyChipOrderToConvert, Func<RoulettePhaseDescription> betPhaseFunc, Func<RoulettePhaseDescription> rollPhaseFunc, Func<RoulettePhaseDescription> dollyPhaseFunc, Func<RoulettePhaseDescription> rewardPhaseFunc)
	{
	}
}
