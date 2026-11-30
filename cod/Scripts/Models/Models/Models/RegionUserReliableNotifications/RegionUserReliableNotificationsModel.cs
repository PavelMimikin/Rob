using Framework.Replication.Data.Set;
using Models.References;

namespace Models.Models.RegionUserReliableNotifications
{
	public class RegionUserReliableNotificationsModel
	{
		private readonly ISetData<ReliableNotificationDescription> _data;

		public RegionUserReliableNotificationsModel(ISetData<ReliableNotificationDescription> data)
		{
		}

		public bool IsSet(ReliableNotificationDescription description)
		{
			return false;
		}

		public void Set(ReliableNotificationDescription description)
		{
		}

		public void Unset(ReliableNotificationDescription description)
		{
		}

		public void Clear()
		{
		}

		public void ClearRealmScoped()
		{
		}
	}
}
