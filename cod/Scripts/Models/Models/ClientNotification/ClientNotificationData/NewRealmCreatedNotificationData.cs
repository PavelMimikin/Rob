using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Data.Realm;

namespace Models.ClientNotification.ClientNotificationData
{
	public class NewRealmCreatedNotificationData : CompositeData, IPrimitiveData<ClientNotification.NewRealmCreated>, IData
	{
		private readonly RealmIdData _id;

		private readonly RealmNameData _name;

		private readonly TimestampData _startTs;

		private readonly RealmVersionData _version;

		public ClientNotification.NewRealmCreated Value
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
