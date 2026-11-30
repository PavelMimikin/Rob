using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class ExpiringResourceDescription
	{
		[CompilerGenerated]
		private readonly long _003CBeginTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CPeriodDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCooldown_003Ek__BackingField;

		public long BeginTs
		{
			[CompilerGenerated]
			get
			{
				return _003CBeginTs_003Ek__BackingField;
			}
		}

		public long PeriodDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CPeriodDuration_003Ek__BackingField;
			}
		}

		public int Count
		{
			[CompilerGenerated]
			get
			{
				return _003CCount_003Ek__BackingField;
			}
		}

		public long Cooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CCooldown_003Ek__BackingField;
			}
		}

		public ExpiringResourceDescription(long beginTs, long periodDuration, int count, long cooldown)
		{
		}

		public int GetPeriodIndex(long ts)
		{
			return 0;
		}

		public long GetPeriodStartTs(int periodIndex)
		{
			return 0L;
		}
	}
}
