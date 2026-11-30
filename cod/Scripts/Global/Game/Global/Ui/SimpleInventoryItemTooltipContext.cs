using System.Runtime.CompilerServices;
using Models.References.Inventory;

namespace Game.Global.UI
{
	public class SimpleInventoryItemTooltipContext : ITooltipContext
	{
		[CompilerGenerated]
		private readonly InventoryItemDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHideInventoryItemCost_003Ek__BackingField;

		public InventoryItemDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public bool HideInventoryItemCost
		{
			[CompilerGenerated]
			get
			{
				return _003CHideInventoryItemCost_003Ek__BackingField;
			}
		}

		public SimpleInventoryItemTooltipContext(InventoryItemDescription description, bool hideInventoryItemCost = false)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
