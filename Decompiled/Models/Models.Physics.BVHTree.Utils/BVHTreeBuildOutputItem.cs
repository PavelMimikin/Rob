using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.Physics.BVHTree.Utils;

public record BVHTreeBuildOutputItem(int Index, int Parent, int Child1, int Child2)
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

	public int Index { get; set; }

	public int Parent { get; set; }

	public int Child1 { get; set; }

	public int Child2 { get; set; }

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
	public virtual bool Equals(BVHTreeBuildOutputItem? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected BVHTreeBuildOutputItem(BVHTreeBuildOutputItem original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int Index, out int Parent, out int Child1, out int Child2)
	{
		Index = default;
		Parent = default;
		Child1 = default;
		Child2 = default;
	}
}
