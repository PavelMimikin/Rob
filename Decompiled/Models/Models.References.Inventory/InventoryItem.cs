using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.References.Inventory;

public record InventoryItem(InventoryItemDescription Description, int Count, int Ammo, int Durability, int CumulativePoints)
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

	public InventoryItemDescription Description { get; set; }

	public int Count { get; set; }

	public int Ammo { get; set; }

	public int Durability { get; set; }

	public int CumulativePoints { get; set; }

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
	public virtual bool Equals(InventoryItem? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected InventoryItem(InventoryItem original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out InventoryItemDescription Description, out int Count, out int Ammo, out int Durability, out int CumulativePoints)
	{
		Description = null;
		Count = default;
		Ammo = default;
		Durability = default;
		CumulativePoints = default;
	}
}
