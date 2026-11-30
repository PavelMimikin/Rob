using System;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.References.SecurityAlarm;

namespace Models.Data
{
	public class LocationSecurityAlarmsData : ReferenceMapData<LocationSecurityAlarmDescription, IPrimitiveData<long>>
	{
		public LocationSecurityAlarmsData(ReadOnlyEnum<LocationSecurityAlarmDescription> descriptions)
			: base((IEnum<LocationSecurityAlarmDescription>)null, (Func<LocationSecurityAlarmDescription, IPrimitiveData<long>>)null)
		{
		}
	}
}
