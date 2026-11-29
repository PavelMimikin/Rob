using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.References.BuildingLoot;

public record BuildingLootEntityIds(int ModelEntityId, int InventoryEntityId)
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

	public int ModelEntityId { get; set; }

	public int InventoryEntityId { get; set; }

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
	public virtual bool Equals(BuildingLootEntityIds? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected BuildingLootEntityIds(BuildingLootEntityIds original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out int InventoryEntityId)
	{
		ModelEntityId = default;
		InventoryEntityId = default;
	}
}
