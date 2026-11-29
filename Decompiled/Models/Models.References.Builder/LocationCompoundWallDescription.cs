using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.References.DefenseBlock;
using Models.References.Door;

namespace Models.References.Builder;

public record LocationCompoundWallDescription(IReadOnlyDictionary<CompoundWallDoorSlotDescription, LocationBuilderDoorDescription> Doors, IReadOnlyList<OBB> Obbs, AABB Aabb, LocationDefenseBlockDescription DefenseBlockDescription)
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

	public IReadOnlyDictionary<CompoundWallDoorSlotDescription, LocationBuilderDoorDescription> Doors { get; set; }

	public IReadOnlyList<OBB> Obbs { get; set; }

	public AABB Aabb { get; set; }

	public LocationDefenseBlockDescription DefenseBlockDescription { get; set; }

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
	public virtual bool Equals(LocationCompoundWallDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationCompoundWallDescription(LocationCompoundWallDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyDictionary<CompoundWallDoorSlotDescription, LocationBuilderDoorDescription> Doors, out IReadOnlyList<OBB> Obbs, out AABB Aabb, out LocationDefenseBlockDescription DefenseBlockDescription)
	{
		Doors = null;
		Obbs = null;
		Aabb = default;
		DefenseBlockDescription = null;
	}
}
