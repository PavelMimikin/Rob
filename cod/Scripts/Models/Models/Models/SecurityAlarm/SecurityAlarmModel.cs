using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.References.SecurityAlarm;

namespace Models.Models.SecurityAlarm
{
	public class SecurityAlarmModel
	{
		private readonly IPrimitiveData<long> _alarmTs;

		private readonly IPrimitiveData<bool> _isAlarm;

		private readonly IPrimitiveData<bool> _isHacked;

		[CompilerGenerated]
		private readonly LocationSecurityAlarmDescription _003CDescription_003Ek__BackingField;

		public LocationSecurityAlarmDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public long AlarmTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public bool IsAlarm
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsHacked
		{
			get
			{
				return false;
			}
		}

		public bool IsAlarmReadyToActivate
		{
			get
			{
				return false;
			}
		}

		public SecurityAlarmModel(LocationSecurityAlarmDescription locationSecurityAlarmDescription, IPrimitiveData<long> alarmTs, IPrimitiveData<bool> isAlarm, IPrimitiveData<bool> isHacked)
		{
		}

		public void Reset()
		{
		}
	}
}
