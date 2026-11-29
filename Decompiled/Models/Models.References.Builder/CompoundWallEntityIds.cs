using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Door;

namespace Models.References.Builder;

public record CompoundWallEntityIds(IReadOnlyDictionary<CompoundWallDoorSlotDescription, int> DoorIds, DefenseBlockEntityIds DefenseBlockEntityIds)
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

	public IReadOnlyDictionary<CompoundWallDoorSlotDescription, int> DoorIds { get; set; }

	public DefenseBlockEntityIds DefenseBlockEntityIds { get; set; }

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
	public virtual bool Equals(CompoundWallEntityIds? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CompoundWallEntityIds(CompoundWallEntityIds original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyDictionary<CompoundWallDoorSlotDescription, int> DoorIds, out DefenseBlockEntityIds DefenseBlockEntityIds)
	{
		DoorIds = null;
		DefenseBlockEntityIds = null;
	}
}
