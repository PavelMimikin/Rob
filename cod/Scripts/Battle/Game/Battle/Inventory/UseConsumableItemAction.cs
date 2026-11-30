using System.Runtime.CompilerServices;

namespace Game.Battle.Inventory
{
	[IsReadOnly]
	public struct UseConsumableItemAction : IItemAction
	{
		[CompilerGenerated]
		private readonly IItemMoveContext _003CFrom_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CInventoryEntityId_003Ek__BackingField;

		public IItemMoveContext From
		{
			[CompilerGenerated]
			get
			{
				return _003CFrom_003Ek__BackingField;
			}
		}

		public int InventoryEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryEntityId_003Ek__BackingField;
			}
		}

		public UseConsumableItemAction(IItemMoveContext from, int inventoryEntityId)
		{
			_003CFrom_003Ek__BackingField = null;
			_003CInventoryEntityId_003Ek__BackingField = 0;
		}
	}
}
