using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.UI.Tooltip
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class FurnitureTooltipData : IEquatable<FurnitureTooltipData>
	{
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public int CargoCount { get; set; }

		public int InventoryCellCount { get; set; }

		public FurnitureTooltipData(int CargoCount, int InventoryCellCount)
		{
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(FurnitureTooltipData left, FurnitureTooltipData right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(FurnitureTooltipData left, FurnitureTooltipData right)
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
		public virtual bool Equals(FurnitureTooltipData other)
		{
			return false;
		}

		[CompilerGenerated]
		protected FurnitureTooltipData(FurnitureTooltipData original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int CargoCount, out int InventoryCellCount)
		{
			CargoCount = default(int);
			InventoryCellCount = default(int);
		}
	}
}
