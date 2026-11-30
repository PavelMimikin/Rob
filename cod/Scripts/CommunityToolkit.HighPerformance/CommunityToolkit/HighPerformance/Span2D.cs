using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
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
	public struct Span2D<T>
	{
		[Nullable(0)]
		[IsByRefLike]
		[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
		public struct Enumerator
		{
			[Nullable(new byte[] { 0, 1 })]
			private readonly Span<T> span;

			private readonly int width;

			private readonly int stride;

			private int x;

			private int y;

			public ref T Current
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				[IsReadOnly]
				get
				{
					throw null;
				}
			}

			internal Enumerator([Nullable(new byte[] { 0, 1 })] Span2D<T> span)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				this.span = default(Span<T>);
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
		private readonly Span<T> span;

		private readonly int width;

		internal readonly int Stride;

		[Nullable(new byte[] { 0, 1 })]
		public static Span2D<T> Empty
		{
			get
			{
				return default(Span2D<T>);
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

		public ref T this[int row, int column]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				throw null;
			}
		}

		public ref T this[Index row, Index column]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				throw null;
			}
		}

		[Nullable(new byte[] { 0, 1 })]
		public Span2D<T> this[Range rows, Range columns]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return default(Span2D<T>);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal Span2D(ref T value, int height, int width, int pitch)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(Span<T>);
			this.width = 0;
			Stride = 0;
		}

		[NullableContext(0)]
		public unsafe Span2D(void* pointer, int height, int width, int pitch)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(Span<T>);
			this.width = 0;
			Stride = 0;
		}

		public Span2D(T[] array, int height, int width)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(Span<T>);
			this.width = 0;
			Stride = 0;
		}

		public Span2D(T[] array, int offset, int height, int width, int pitch)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(Span<T>);
			this.width = 0;
			Stride = 0;
		}

		public Span2D([Nullable(new byte[] { 2, 1 })] T[,] array)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(Span<T>);
			width = 0;
			Stride = 0;
		}

		public Span2D([Nullable(new byte[] { 2, 1 })] T[,] array, int row, int column, int height, int width)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(Span<T>);
			this.width = 0;
			Stride = 0;
		}

		public Span2D(T[,,] array, int depth)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(Span<T>);
			width = 0;
			Stride = 0;
		}

		public Span2D(T[,,] array, int depth, int row, int column, int height, int width)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(Span<T>);
			this.width = 0;
			Stride = 0;
		}

		internal Span2D([Nullable(new byte[] { 0, 1 })] Span<T> span, int height, int width)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			this.span = default(Span<T>);
			this.width = 0;
			Stride = 0;
		}

		internal Span2D([Nullable(new byte[] { 0, 1 })] Span<T> span, int offset, int height, int width, int pitch)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			this.span = default(Span<T>);
			this.width = 0;
			Stride = 0;
		}

		public static Span2D<T> DangerousCreate(ref T value, int height, int width, int pitch)
		{
			return default(Span2D<T>);
		}

		public void Clear()
		{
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

		public void Fill(T value)
		{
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

		public Span2D<T> Slice(int row, int column, int height, int width)
		{
			return default(Span2D<T>);
		}

		public Span<T> GetRowSpan(int row)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<T>);
		}

		public bool TryGetSpan([Nullable(new byte[] { 0, 1 })] out Span<T> span)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			span = default(Span<T>);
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

		public static bool operator ==([Nullable(new byte[] { 0, 1 })] Span2D<T> left, [Nullable(new byte[] { 0, 1 })] Span2D<T> right)
		{
			return false;
		}

		public static bool operator !=([Nullable(new byte[] { 0, 1 })] Span2D<T> left, [Nullable(new byte[] { 0, 1 })] Span2D<T> right)
		{
			return false;
		}

		public static implicit operator Span2D<T>([Nullable(new byte[] { 2, 1 })] T[,] array)
		{
			return default(Span2D<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public RefEnumerable<T> GetRow(int row)
		{
			return default(RefEnumerable<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public RefEnumerable<T> GetColumn(int column)
		{
			return default(RefEnumerable<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(0)]
		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}
	}
}
