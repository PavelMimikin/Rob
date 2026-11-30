using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class RealmScheduleConfig
	{
		[CompilerGenerated]
		private readonly long[] _003CTimesSinceWeekStart_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CMissedRealmCreateMaxDelay_003Ek__BackingField;

		public long[] TimesSinceWeekStart
		{
			[CompilerGenerated]
			get
			{
				return _003CTimesSinceWeekStart_003Ek__BackingField;
			}
		}

		public long MissedRealmCreateMaxDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CMissedRealmCreateMaxDelay_003Ek__BackingField;
			}
		}

		public bool HasTimes
		{
			get
			{
				return false;
			}
		}

		public RealmScheduleConfig(long[] timesSinceWeekStart, long missedRealmCreateMaxDelay)
		{
		}
	}
}
