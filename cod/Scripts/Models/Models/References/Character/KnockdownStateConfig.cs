using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Character
{
	[BinarySerializable]
	public class KnockdownStateConfig
	{
		[CompilerGenerated]
		private readonly long _003CEnterStateDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CIdleStateDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CLeaveStateDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTotalDuration_003Ek__BackingField;

		public long EnterStateDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CEnterStateDuration_003Ek__BackingField;
			}
		}

		public long IdleStateDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CIdleStateDuration_003Ek__BackingField;
			}
		}

		public long LeaveStateDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CLeaveStateDuration_003Ek__BackingField;
			}
		}

		public long TotalDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CTotalDuration_003Ek__BackingField;
			}
		}

		public KnockdownStateConfig(long enterStateDuration, long idleStateDuration, long leaveStateDuration)
		{
		}
	}
}
