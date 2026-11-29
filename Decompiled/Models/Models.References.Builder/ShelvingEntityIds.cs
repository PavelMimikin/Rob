using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoInventory;

namespace Models.References.Builder;

public record ShelvingEntityIds(int ModelEntityId, IReadOnlyDictionary<CargoInventorySlotDescription, int> SlotEntityIds)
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

	public IReadOnlyDictionary<CargoInventorySlotDescription, int> SlotEntityIds { get; set; }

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
	public virtual bool Equals(ShelvingEntityIds? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ShelvingEntityIds(ShelvingEntityIds original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out IReadOnlyDictionary<CargoInventorySlotDescription, int> SlotEntityIds)
	{
		ModelEntityId = default;
		SlotEntityIds = null;
	}
}
