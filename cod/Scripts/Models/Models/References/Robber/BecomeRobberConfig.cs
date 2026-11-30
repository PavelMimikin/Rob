using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Robber
{
	[BinarySerializable]
	public class BecomeRobberConfig
	{
		[CompilerGenerated]
		private readonly long _003CPreCastDurationTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CPostCastDurationTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCastDurationTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CProcessDurationTime_003Ek__BackingField;

		public long PreCastDurationTime
		{
			[CompilerGenerated]
			get
			{
				return _003CPreCastDurationTime_003Ek__BackingField;
			}
		}

		public long PostCastDurationTime
		{
			[CompilerGenerated]
			get
			{
				return _003CPostCastDurationTime_003Ek__BackingField;
			}
		}

		public long CastDurationTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCastDurationTime_003Ek__BackingField;
			}
		}

		public long ProcessDurationTime
		{
			[CompilerGenerated]
			get
			{
				return _003CProcessDurationTime_003Ek__BackingField;
			}
		}

		public BecomeRobberConfig(long preCastDurationTime, long postCastDurationTime, long castDurationTime)
		{
		}
	}
}
