using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.ClientNotification.ClientNotificationData
{
	public class LocationPlotAlarmNotificationData : CompositeData, IPrimitiveData<ClientNotification.LocationPlotAlarm>, IData
	{
		private readonly IPrimitiveData<long> _ownerPublicId;

		private readonly IPrimitiveData<string> _ownerName;

		public ClientNotification.LocationPlotAlarm Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}
