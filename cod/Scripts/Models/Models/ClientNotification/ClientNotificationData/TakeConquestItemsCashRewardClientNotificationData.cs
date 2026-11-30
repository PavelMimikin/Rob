using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.ClientNotification.ClientNotificationData
{
	public class TakeConquestItemsCashRewardClientNotificationData : CompositeData, IPrimitiveData<ClientNotification.TakeConquestItemsCashReward>, IData
	{
		private readonly IPrimitiveData<string> _clanName;

		public ClientNotification.TakeConquestItemsCashReward Value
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
