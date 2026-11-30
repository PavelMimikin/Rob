using System;
using System.Buffers;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Memory.Views;

namespace CommunityToolkit.HighPerformance
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	[DebuggerTypeProxy(typeof(MemoryDebugView2D<>))]
	[DebuggerDisplay("{ToString(),raw}")]
	public struct ReadOnlyMemory2D<T> : IEquatable<ReadOnlyMemory2D<T>>
	{
		[Nullable(2)]
		private readonly object instance;

		[System.Runtime.CompilerServices.NativeInteger]
		private readonly IntPtr offset;

		private readonly int height;

		private readonly int width;

		private readonly int pitch;

		[Nullable(new byte[] { 0, 1 })]
		public static ReadOnlyMemory2D<T> Empty
		{
			get
			{
				return default(ReadOnlyMemory2D<T>);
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

		[Nullable(new byte[] { 0, 1 })]
		public ReadOnlySpan2D<T> Span
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return default(ReadOnlySpan2D<T>);
			}
		}

		[Nullable(new byte[] { 0, 1 })]
		public ReadOnlyMemory2D<T> this[Range rows, Range columns]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return default(ReadOnlyMemory2D<T>);
			}
		}

		public ReadOnlyMemory2D(string text, int height, int width)
		{
			instance = null;
			offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			pitch = 0;
		}

		public ReadOnlyMemory2D(string text, int offset, int height, int width, int pitch)
		{
			instance = null;
			this.offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			this.pitch = 0;
		}

		public ReadOnlyMemory2D(T[] array, int height, int width)
		{
			instance = null;
			offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			pitch = 0;
		}

		public ReadOnlyMemory2D(T[] array, int offset, int height, int width, int pitch)
		{
			instance = null;
			this.offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			this.pitch = 0;
		}

		public ReadOnlyMemory2D([Nullable(new byte[] { 2, 1 })] T[,] array)
		{
			instance = null;
			offset = (IntPtr)0;
			height = 0;
			width = 0;
			pitch = 0;
		}

		public ReadOnlyMemory2D([Nullable(new byte[] { 2, 1 })] T[,] array, int row, int column, int height, int width)
		{
			instance = null;
			offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			pitch = 0;
		}

		public ReadOnlyMemory2D(T[,,] array, int depth)
		{
			instance = null;
			offset = (IntPtr)0;
			height = 0;
			width = 0;
			pitch = 0;
		}

		public ReadOnlyMemory2D(T[,,] array, int depth, int row, int column, int height, int width)
		{
			instance = null;
			offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			pitch = 0;
		}

		public ReadOnlyMemory2D(MemoryManager<T> memoryManager, int height, int width)
		{
			instance = null;
			offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			pitch = 0;
		}

		public ReadOnlyMemory2D(MemoryManager<T> memoryManager, int offset, int height, int width, int pitch)
		{
			instance = null;
			this.offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			this.pitch = 0;
		}

		internal ReadOnlyMemory2D([Nullable(new byte[] { 0, 1 })] ReadOnlyMemory<T> memory, int height, int width)
		{
			instance = null;
			offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			pitch = 0;
		}

		internal ReadOnlyMemory2D([Nullable(new byte[] { 0, 1 })] ReadOnlyMemory<T> memory, int offset, int height, int width, int pitch)
		{
			instance = null;
			this.offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			this.pitch = 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private ReadOnlyMemory2D(object instance, IntPtr offset, int height, int width, int pitch)
		{
			this.instance = null;
			this.offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			this.pitch = 0;
		}

		public static ReadOnlyMemory2D<T> DangerousCreate(object instance, ref T value, int height, int width, int pitch)
		{
			return default(ReadOnlyMemory2D<T>);
		}

		public ReadOnlyMemory2D<T> Slice(int row, int column, int height, int width)
		{
			return default(ReadOnlyMemory2D<T>);
		}

		public void CopyTo([Nullable(new byte[] { 0, 1 })] Memory<T> destination)
		{
		}

		public bool TryCopyTo([Nullable(new byte[] { 0, 1 })] Memory<T> destination)
		{
			return false;
		}

		public void CopyTo([Nullable(new byte[] { 0, 1 })] Memory2D<T> destination)
		{
		}

		public bool TryCopyTo([Nullable(new byte[] { 0, 1 })] Memory2D<T> destination)
		{
			return false;
		}

		public MemoryHandle Pin()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(MemoryHandle);
		}

		public bool TryGetMemory([Nullable(new byte[] { 0, 1 })] out ReadOnlyMemory<T> memory)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			memory = default(ReadOnlyMemory<T>);
			return false;
		}

		public T[,] ToArray()
		{
			return null;
		}

		[NullableContext(2)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals([Nullable(new byte[] { 0, 1 })] ReadOnlyMemory2D<T> other)
		{
			return false;
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return 0;
		}

		public override string ToString()
		{
			return null;
		}

		public static implicit operator ReadOnlyMemory2D<T>([Nullable(new byte[] { 2, 1 })] T[,] array)
		{
			return default(ReadOnlyMemory2D<T>);
		}

		public static implicit operator ReadOnlyMemory2D<T>([Nullable(new byte[] { 0, 1 })] Memory2D<T> memory)
		{
			return default(ReadOnlyMemory2D<T>);
		}
	}
}
