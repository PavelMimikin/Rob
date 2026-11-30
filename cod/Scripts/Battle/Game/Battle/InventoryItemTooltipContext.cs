using System.Runtime.CompilerServices;
using Game.Battle.Inventory;
using Game.Global.UI;

namespace Game.Battle
{
	public class InventoryItemTooltipContext : ITooltipContext
	{
		[CompilerGenerated]
		private readonly IItemMoveContext _003CContext_003Ek__BackingField;

		public IItemMoveContext Context
		{
			[CompilerGenerated]
			get
			{
				return _003CContext_003Ek__BackingField;
			}
		}

		public InventoryItemTooltipContext(IItemMoveContext context)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
