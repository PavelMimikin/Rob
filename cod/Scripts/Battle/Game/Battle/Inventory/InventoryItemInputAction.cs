using System.Runtime.CompilerServices;

namespace Game.Battle.Inventory
{
	public class InventoryItemInputAction : IUseItemAction
	{
		[CompilerGenerated]
		private readonly IItemMoveContext _003CFrom_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IItemMoveContext _003CTo_003Ek__BackingField;

		public IItemMoveContext From
		{
			[CompilerGenerated]
			get
			{
				return _003CFrom_003Ek__BackingField;
			}
		}

		public IItemMoveContext To
		{
			[CompilerGenerated]
			get
			{
				return _003CTo_003Ek__BackingField;
			}
		}

		public InventoryItemInputAction(IItemMoveContext from, IItemMoveContext to)
		{
		}
	}
}
