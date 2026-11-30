using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.ClientNotification.ClientNotificationData
{
	public class ChargeCumulativeItemNotificationData : CompositeData, IPrimitiveData<ClientNotification.ChargeCumulativeItems>, IData
	{
		private readonly IPrimitiveData<InventoryItemDescription> _item;

		private readonly IPrimitiveData<int> _earnedPoints;

		private readonly IPrimitiveData<bool> _isCharged;

		public ClientNotification.ChargeCumulativeItems Value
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
