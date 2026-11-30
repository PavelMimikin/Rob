using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Building
{
	[BinarySerializable]
	public class SecurityAlarmConfig
	{
		[CompilerGenerated]
		private readonly long _003CTriggerDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CAlarmDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPanelRepairCoinsReward_003Ek__BackingField;

		public long TriggerDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CTriggerDuration_003Ek__BackingField;
			}
		}

		public long AlarmDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CAlarmDuration_003Ek__BackingField;
			}
		}

		public int PanelRepairCoinsReward
		{
			[CompilerGenerated]
			get
			{
				return _003CPanelRepairCoinsReward_003Ek__BackingField;
			}
		}

		public SecurityAlarmConfig(long triggerDuration, long alarmDuration, int panelRepairCoinsReward)
		{
		}
	}
}
