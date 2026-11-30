using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Models.Models.ItemInHands
{
	public class ItemInHandsModel
	{
		[CompilerGenerated]
		private readonly IInventoryItemModel _003CCurrent_003Ek__BackingField;

		public IInventoryItemModel Current
		{
			[CompilerGenerated]
			get
			{
				return _003CCurrent_003Ek__BackingField;
			}
		}

		public ItemInHandsModel(IPrimitiveData<InventoryItemDescription> current)
		{
		}
	}
}
