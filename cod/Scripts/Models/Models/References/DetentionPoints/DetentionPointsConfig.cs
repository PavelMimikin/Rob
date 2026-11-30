using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.DetentionPoints
{
	[BinarySerializable]
	public class DetentionPointsConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CDecreaseTickDurationAfterIncreaseAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CDecreaseTickDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDecreaseTickAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CIncreasePointsForKnockdownCooldown_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CIncreasePointsForBlockEntitiesPeriod_003Ek__BackingField;

		public int MaxAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxAmount_003Ek__BackingField;
			}
		}

		public long DecreaseTickDurationAfterIncreaseAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CDecreaseTickDurationAfterIncreaseAmount_003Ek__BackingField;
			}
		}

		public long DecreaseTickDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CDecreaseTickDuration_003Ek__BackingField;
			}
		}

		public int DecreaseTickAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CDecreaseTickAmount_003Ek__BackingField;
			}
		}

		public long IncreasePointsForKnockdownCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CIncreasePointsForKnockdownCooldown_003Ek__BackingField;
			}
		}

		public long IncreasePointsForBlockEntitiesPeriod
		{
			[CompilerGenerated]
			get
			{
				return _003CIncreasePointsForBlockEntitiesPeriod_003Ek__BackingField;
			}
		}

		public DetentionPointsConfig(int maxAmount, long decreaseTickDurationAfterIncreaseAmount, long decreaseTickDuration, int decreaseTickAmount, long increasePointsForKnockdownCooldown, long increasePointsForBlockEntitiesPeriod)
		{
		}
	}
}
