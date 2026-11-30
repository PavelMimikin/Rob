using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ArrayShape
	{
		[CompilerGenerated]
		private readonly int _003CRank_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Collections.Immutable.ImmutableArray<int> _003CSizes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Collections.Immutable.ImmutableArray<int> _003CLowerBounds_003Ek__BackingField;

		public int Rank
		{
			[CompilerGenerated]
			get
			{
				return _003CRank_003Ek__BackingField;
			}
		}

		public System.Collections.Immutable.ImmutableArray<int> Sizes
		{
			[CompilerGenerated]
			get
			{
				return _003CSizes_003Ek__BackingField;
			}
		}

		public System.Collections.Immutable.ImmutableArray<int> LowerBounds
		{
			[CompilerGenerated]
			get
			{
				return _003CLowerBounds_003Ek__BackingField;
			}
		}

		public ArrayShape(int rank, System.Collections.Immutable.ImmutableArray<int> sizes, System.Collections.Immutable.ImmutableArray<int> lowerBounds)
		{
			_003CRank_003Ek__BackingField = 0;
			_003CSizes_003Ek__BackingField = default(System.Collections.Immutable.ImmutableArray<int>);
			_003CLowerBounds_003Ek__BackingField = default(System.Collections.Immutable.ImmutableArray<int>);
		}
	}
}
