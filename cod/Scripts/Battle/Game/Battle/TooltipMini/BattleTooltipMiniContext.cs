using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Battle.Inventory;
using Game.Global.TooltipMini;

namespace Game.Battle.TooltipMini
{
	public static class BattleTooltipMiniContext
	{
		public class InventoryItem : TooltipMiniContext, IEquatable<InventoryItem>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public IItemMoveContext Context { get; set; }

			public InventoryItem(IItemMoveContext Context)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(InventoryItem left, InventoryItem right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(InventoryItem left, InventoryItem right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(TooltipMiniContext other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(InventoryItem other)
			{
				return false;
			}

			[CompilerGenerated]
			protected InventoryItem([System.Runtime.CompilerServices.Nullable(1)] InventoryItem original)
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
}
