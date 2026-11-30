using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Roulette
{
	[BinarySerializable]
	public class RouletteConfig
	{
		public const int NoWinningNumber = -1;

		public const int MaxWinningNumber = 36;

		[CompilerGenerated]
		private readonly int _003CMaxBetAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxRewardAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CClientNotificationThreshold_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<RouletteChipDescription>> _003CLazyChipOrderToConvert_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<RoulettePhaseDescription> _003CBetPhaseFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<RoulettePhaseDescription> _003CRollPhaseFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<RoulettePhaseDescription> _003CDollyPhaseFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<RoulettePhaseDescription> _003CRewardPhaseFunc_003Ek__BackingField;

		public int MaxBetAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxBetAmount_003Ek__BackingField;
			}
		}

		public int MaxRewardAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxRewardAmount_003Ek__BackingField;
			}
		}

		public int ClientNotificationThreshold
		{
			[CompilerGenerated]
			get
			{
				return _003CClientNotificationThreshold_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyList<RouletteChipDescription>> LazyChipOrderToConvert
		{
			[CompilerGenerated]
			get
			{
				return _003CLazyChipOrderToConvert_003Ek__BackingField;
			}
		}

		public IReadOnlyList<RouletteChipDescription> ChipOrderToConvert
		{
			get
			{
				return null;
			}
		}

		public Func<RoulettePhaseDescription> BetPhaseFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBetPhaseFunc_003Ek__BackingField;
			}
		}

		public RoulettePhaseDescription BetPhase
		{
			get
			{
				return null;
			}
		}

		public Func<RoulettePhaseDescription> RollPhaseFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CRollPhaseFunc_003Ek__BackingField;
			}
		}

		public RoulettePhaseDescription RollPhase
		{
			get
			{
				return null;
			}
		}

		public Func<RoulettePhaseDescription> DollyPhaseFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDollyPhaseFunc_003Ek__BackingField;
			}
		}

		public RoulettePhaseDescription DollyPhase
		{
			get
			{
				return null;
			}
		}

		public Func<RoulettePhaseDescription> RewardPhaseFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CRewardPhaseFunc_003Ek__BackingField;
			}
		}

		public RoulettePhaseDescription RewardPhase
		{
			get
			{
				return null;
			}
		}

		public RouletteConfig(int maxBetAmount, int maxRewardAmount, int clientNotificationThreshold, Lazy<IReadOnlyList<RouletteChipDescription>> lazyChipOrderToConvert, Func<RoulettePhaseDescription> betPhaseFunc, Func<RoulettePhaseDescription> rollPhaseFunc, Func<RoulettePhaseDescription> dollyPhaseFunc, Func<RoulettePhaseDescription> rewardPhaseFunc)
		{
		}
	}
}
