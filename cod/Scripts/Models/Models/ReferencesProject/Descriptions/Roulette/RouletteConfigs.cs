using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Roulette;

namespace Models.ReferencesProject.Descriptions.Roulette
{
	public static class RouletteConfigs
	{
		[CompilerGenerated]
		private static readonly RouletteConfig _003CDefault_003Ek__BackingField;

		public static RouletteConfig Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		private static RouletteConfig New(int maxBetAmount, int maxRewardAmount, int clientNotificationThreshold, IReadOnlyList<RouletteChipDescription> chipOrderToConvert, RoulettePhaseDescription betPhase, RoulettePhaseDescription rollPhase, RoulettePhaseDescription dollyPhase, RoulettePhaseDescription rewardPhase)
		{
			return null;
		}
	}
}
