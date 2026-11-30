using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class RealmRegionConfig
	{
		[CompilerGenerated]
		private readonly RealmScheduleConfig _003CScheduleConfig_003Ek__BackingField;

		public RealmScheduleConfig ScheduleConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CScheduleConfig_003Ek__BackingField;
			}
		}

		public RealmRegionConfig(RealmScheduleConfig scheduleConfig)
		{
		}
	}
}
