using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.ClientNotification.ClientNotificationData
{
	public class CriminalNeutralizeRewardClientNotificationData : CompositeData, IPrimitiveData<ClientNotification.CriminalNeutralizeReward>, IData
	{
		private readonly IPrimitiveData<long> _publicId;

		private readonly IPrimitiveData<string> _name;

		private readonly IPrimitiveData<string> _clanTag;

		public ClientNotification.CriminalNeutralizeReward Value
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
