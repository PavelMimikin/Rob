using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Data
{
	public class PocketSlotData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<InventoryItemDescription> _003CItem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CStackAmount_003Ek__BackingField;

		public IPrimitiveData<InventoryItemDescription> Item
		{
			[CompilerGenerated]
			get
			{
				return _003CItem_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> StackAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CStackAmount_003Ek__BackingField;
			}
		}
	}
}
