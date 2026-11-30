using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Framework.Replication.PrimitiveSerializer;
using Models.Models.InventorySlot;

namespace Models.Data
{
	public class InventorySlotData : PrimitiveData<InventorySlot>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		private static readonly IPrimitiveSerializer<InventorySlot> _inventorySlotserializer;

		public InventorySlotData()
			: base((IPrimitiveSerializer<InventorySlot>)null, default(InventorySlot))
		{
		}
	}
}
