using Framework.Replication.Data;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;

namespace Models.ClientNotification.ClientNotificationData
{
	public class LootInfoClientNotificationData : CompositeData, IPrimitiveData<ClientNotification.LootInfo>, IData
	{
		private readonly ListData<LootInfoItemData> _items;

		public ClientNotification.LootInfo Value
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
