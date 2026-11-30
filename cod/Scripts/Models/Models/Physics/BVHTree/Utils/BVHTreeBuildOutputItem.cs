using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.Physics.BVHTree.Utils
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class BVHTreeBuildOutputItem : IEquatable<BVHTreeBuildOutputItem>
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

		public BVHTreeBuildOutputItem(int Index, int Parent, int Child1, int Child2)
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
		public static bool operator !=(BVHTreeBuildOutputItem left, BVHTreeBuildOutputItem right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(BVHTreeBuildOutputItem left, BVHTreeBuildOutputItem right)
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
		public virtual bool Equals(BVHTreeBuildOutputItem other)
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
			Index = default(int);
			Parent = default(int);
			Child1 = default(int);
			Child2 = default(int);
		}
	}
}
