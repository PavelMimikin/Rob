using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Battle.Inventory;
using Game.Global.TooltipMini;

namespace Game.Battle.TooltipMini;

public static class BattleTooltipMiniContext
{
	public record InventoryItem(IItemMoveContext Context) : TooltipMiniContext(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public IItemMoveContext Context { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(InventoryItem? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected InventoryItem(InventoryItem original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IItemMoveContext Context)
		{
			Context = null;
		}
	}
}
