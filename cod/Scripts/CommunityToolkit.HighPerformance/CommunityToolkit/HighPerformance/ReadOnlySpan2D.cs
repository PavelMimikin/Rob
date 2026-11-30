using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommunityToolkit.HighPerformance.Enumerables;
using CommunityToolkit.HighPerformance.Memory.Views;

namespace CommunityToolkit.HighPerformance
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
	[IsReadOnly]
	[DebuggerTypeProxy(typeof(MemoryDebugView2D<>))]
	[DebuggerDisplay("{ToString(),raw}")]
	public struct ReadOnlySpan2D<T>
	{
		[Nullable(0)]
		[IsByRefLike]
		[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
		public struct Enumerator
		{
			[Nullable(new byte[] { 0, 1 })]
			private readonly ReadOnlySpan<T> span;

			private readonly int width;

			private readonly int stride;

			private int x;

			private int y;

			public ref readonly T Current
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				[IsReadOnly]
				get
				{
					throw null;
				}
			}

			internal Enumerator([Nullable(new byte[] { 0, 1 })] ReadOnlySpan2D<T> span)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				this.span = default(ReadOnlySpan<T>);
				width = 0;
				stride = 0;
				x = 0;
				y = 0;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool MoveNext()
			{
				return false;
			}
		}

		[Nullable(new byte[] { 0, 1 })]
		private readonly ReadOnlySpan<T> span;

		private readonly int width;

		private readonly int stride;

		[Nullable(new byte[] { 0, 1 })]
		public static ReadOnlySpan2D<T> Empty
		{
			get
			{
				return default(ReadOnlySpan2D<T>);
			}
		}

		public bool IsEmpty
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return false;
			}
		}

		[System.Runtime.CompilerServices.NativeInteger]
		public IntPtr Length
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return (IntPtr)0;
			}
		}

		public int Height
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0;
			}
		}

		public int Width
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0;
			}
		}

		public ref readonly T this[int row, int column]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				throw null;
			}
		}

		public ref readonly T this[Index row, Index column]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				throw null;
			}
		}

		[Nullable(new byte[] { 0, 1 })]
		public ReadOnlySpan2D<T> this[Range rows, Range columns]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return default(ReadOnlySpan2D<T>);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal ReadOnlySpan2D([In][IsReadOnly] ref T value, int height, int width, int pitch)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(ReadOnlySpan<T>);
			this.width = 0;
			stride = 0;
		}

		[NullableContext(0)]
		public unsafe ReadOnlySpan2D(void* pointer, int height, int width, int pitch)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(ReadOnlySpan<T>);
			this.width = 0;
			stride = 0;
		}

		public ReadOnlySpan2D(T[] array, int height, int width)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(ReadOnlySpan<T>);
			this.width = 0;
			stride = 0;
		}

		public ReadOnlySpan2D(T[] array, int offset, int height, int width, int pitch)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(ReadOnlySpan<T>);
			this.width = 0;
			stride = 0;
		}

		public ReadOnlySpan2D([Nullable(new byte[] { 2, 1 })] T[,] array)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(ReadOnlySpan<T>);
			width = 0;
			stride = 0;
		}

		public ReadOnlySpan2D([Nullable(new byte[] { 2, 1 })] T[,] array, int row, int column, int height, int width)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(ReadOnlySpan<T>);
			this.width = 0;
			stride = 0;
		}

		public ReadOnlySpan2D(T[,,] array, int depth)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(ReadOnlySpan<T>);
			width = 0;
			stride = 0;
		}

		public ReadOnlySpan2D(T[,,] array, int depth, int row, int column, int height, int width)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(ReadOnlySpan<T>);
			this.width = 0;
			stride = 0;
		}

		internal ReadOnlySpan2D([Nullable(new byte[] { 0, 1 })] ReadOnlySpan<T> span, int height, int width)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			this.span = default(ReadOnlySpan<T>);
			this.width = 0;
			stride = 0;
		}

		internal ReadOnlySpan2D([Nullable(new byte[] { 0, 1 })] ReadOnlySpan<T> span, int offset, int height, int width, int pitch)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			this.span = default(ReadOnlySpan<T>);
			this.width = 0;
			stride = 0;
		}

		public static ReadOnlySpan2D<T> DangerousCreate([In][IsReadOnly] ref T value, int height, int width, int pitch)
		{
			return default(ReadOnlySpan2D<T>);
		}

		public void CopyTo([Nullable(new byte[] { 0, 1 })] Span<T> destination)
		{
		}

		public void CopyTo([Nullable(new byte[] { 0, 1 })] Span2D<T> destination)
		{
		}

		public bool TryCopyTo([Nullable(new byte[] { 0, 1 })] Span<T> destination)
		{
			return false;
		}

		public bool TryCopyTo([Nullable(new byte[] { 0, 1 })] Span2D<T> destination)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ref T GetPinnableReference()
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ref T DangerousGetReference()
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ref T DangerousGetReferenceAt(int i, int j)
		{
			throw null;
		}

		public ReadOnlySpan2D<T> Slice(int row, int column, int height, int width)
		{
			return default(ReadOnlySpan2D<T>);
		}

		public ReadOnlySpan<T> GetRowSpan(int row)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<T>);
		}

		public bool TryGetSpan([Nullable(new byte[] { 0, 1 })] out ReadOnlySpan<T> span)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			span = default(ReadOnlySpan<T>);
			return false;
		}

		public T[,] ToArray()
		{
			return null;
		}

		[NullableContext(2)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Equals() on Span will always throw an exception. Use == instead.")]
		public override bool Equals(object obj)
		{
			return false;
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("GetHashCode() on Span will always throw an exception.")]
		public override int GetHashCode()
		{
			return 0;
		}

		public override string ToString()
		{
			return null;
		}

		public static bool operator ==([Nullable(new byte[] { 0, 1 })] ReadOnlySpan2D<T> left, [Nullable(new byte[] { 0, 1 })] ReadOnlySpan2D<T> right)
		{
			return false;
		}

		public static bool operator !=([Nullable(new byte[] { 0, 1 })] ReadOnlySpan2D<T> left, [Nullable(new byte[] { 0, 1 })] ReadOnlySpan2D<T> right)
		{
			return false;
		}

		public static implicit operator ReadOnlySpan2D<T>([Nullable(new byte[] { 2, 1 })] T[,] array)
		{
			return default(ReadOnlySpan2D<T>);
		}

		public static implicit operator ReadOnlySpan2D<T>([Nullable(new byte[] { 0, 1 })] Span2D<T> span)
		{
			return default(ReadOnlySpan2D<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ReadOnlyRefEnumerable<T> GetRow(int row)
		{
			return default(ReadOnlyRefEnumerable<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ReadOnlyRefEnumerable<T> GetColumn(int column)
		{
			return default(ReadOnlyRefEnumerable<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(0)]
		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}
	}
}
