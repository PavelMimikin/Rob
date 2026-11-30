using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.ClientNotification.ClientNotificationData
{
	public class LootInfoItemData : CompositeData
	{
		private readonly IPrimitiveData<InventoryItemDescription> _item;

		private readonly IPrimitiveData<int> _amount;

		private readonly IPrimitiveData<bool> _isLost;

		public InventoryItemDescription Item
		{
			get
			{
				return null;
			}
		}

		public int Amount
		{
			get
			{
				return 0;
			}
		}

		public bool IsLost
		{
			get
			{
				return false;
			}
		}

		public void Set(InventoryItemDescription item, int amount, bool isLost)
		{
		}
	}
}
