using Framework.Replication.Data.Primitive;
using Models.References.SecurityAlarm;

namespace Models.Models.SecurityAlarm;

public class SecurityAlarmModel
{
	private readonly IPrimitiveData<long> _alarmTs;

	private readonly IPrimitiveData<bool> _isAlarm;

	private readonly IPrimitiveData<bool> _isHacked;

	public LocationSecurityAlarmDescription Description { get; }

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

	public bool IsHacked => false;

	public bool IsAlarmReadyToActivate => false;

	public SecurityAlarmModel(LocationSecurityAlarmDescription locationSecurityAlarmDescription, IPrimitiveData<long> alarmTs, IPrimitiveData<bool> isAlarm, IPrimitiveData<bool> isHacked)
	{
	}

	public void Reset()
	{
	}
}
