using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.UI.Tooltip;

public record FurnitureTooltipData(int CargoCount, int InventoryCellCount)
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

	[CompilerGenerated]
	public virtual bool Equals(FurnitureTooltipData? other)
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
		CargoCount = default;
		InventoryCellCount = default;
	}
}
