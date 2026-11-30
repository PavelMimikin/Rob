using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.ClientNotification.ClientNotificationData
{
	public class InventoryItemUsedClientNotificationData : CompositeData, IPrimitiveData<ClientNotification.InventoryItemUsed>, IData
	{
		private readonly IPrimitiveData<InventoryItemDescription> _item;

		private readonly IPrimitiveData<int> _amount;

		public ClientNotification.InventoryItemUsed Value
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
