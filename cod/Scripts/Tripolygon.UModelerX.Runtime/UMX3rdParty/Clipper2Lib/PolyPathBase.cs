using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class PolyPathBase : IEnumerable
	{
		[Nullable(0)]
		private class NodeEnumerator : IEnumerator
		{
			private int position;

			private readonly List<PolyPathBase> _nodes;

			public object Current
			{
				get
				{
					return null;
				}
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public NodeEnumerator(List<PolyPathBase> nodes)
			{
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool MoveNext()
			{
				return false;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void Reset()
			{
			}
		}

		[Nullable(2)]
		internal PolyPathBase _parent;

		internal List<PolyPathBase> _childs;

		public bool IsHole
		{
			get
			{
				return false;
			}
		}

		public int Level
		{
			get
			{
				return 0;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public IEnumerator GetEnumerator()
		{
			return null;
		}

		[NullableContext(2)]
		public PolyPathBase(PolyPathBase parent = null)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private int GetLevel()
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool GetIsHole()
		{
			return false;
		}

		public abstract PolyPathBase AddChild(Path64 p);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Clear()
		{
		}

		internal string ToStringInternal(int idx, int level)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
