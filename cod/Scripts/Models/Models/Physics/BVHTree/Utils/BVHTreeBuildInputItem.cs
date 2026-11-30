using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Models.MathUtils;

namespace Models.Physics.BVHTree.Utils
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class BVHTreeBuildInputItem : IEquatable<BVHTreeBuildInputItem>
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

		public BVHTreeBuildInputItem([In][IsReadOnly] ref AABB AABB, int Index)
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
		public static bool operator !=(BVHTreeBuildInputItem left, BVHTreeBuildInputItem right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(BVHTreeBuildInputItem left, BVHTreeBuildInputItem right)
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
		public virtual bool Equals(BVHTreeBuildInputItem other)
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
			AABB = default(AABB);
			Index = default(int);
		}
	}
}
