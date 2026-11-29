using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;

namespace Models.Physics.BVHTree.Utils;

public record BVHTreeBuildInputItem(in AABB AABB, int Index)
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

	public AABB AABB { get; set; }

	public int Index { get; set; }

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
	public virtual bool Equals(BVHTreeBuildInputItem? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected BVHTreeBuildInputItem(BVHTreeBuildInputItem original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out AABB AABB, out int Index)
	{
		AABB = default;
		Index = default;
	}
}
