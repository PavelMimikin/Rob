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
	public struct Memory2D<T> : IEquatable<Memory2D<T>>
	{
		[Nullable(2)]
		private readonly object instance;

		[System.Runtime.CompilerServices.NativeInteger]
		private readonly IntPtr offset;

		private readonly int height;

		private readonly int width;

		private readonly int pitch;

		[Nullable(new byte[] { 0, 1 })]
		public static Memory2D<T> Empty
		{
			get
			{
				return default(Memory2D<T>);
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
		public Span2D<T> Span
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return default(Span2D<T>);
			}
		}

		[Nullable(new byte[] { 0, 1 })]
		public Memory2D<T> this[Range rows, Range columns]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return default(Memory2D<T>);
			}
		}

		public Memory2D(T[] array, int height, int width)
		{
			instance = null;
			offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			pitch = 0;
		}

		public Memory2D(T[] array, int offset, int height, int width, int pitch)
		{
			instance = null;
			this.offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			this.pitch = 0;
		}

		public Memory2D([Nullable(new byte[] { 2, 1 })] T[,] array)
		{
			instance = null;
			offset = (IntPtr)0;
			height = 0;
			width = 0;
			pitch = 0;
		}

		public Memory2D([Nullable(new byte[] { 2, 1 })] T[,] array, int row, int column, int height, int width)
		{
			instance = null;
			offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			pitch = 0;
		}

		public Memory2D(T[,,] array, int depth)
		{
			instance = null;
			offset = (IntPtr)0;
			height = 0;
			width = 0;
			pitch = 0;
		}

		public Memory2D(T[,,] array, int depth, int row, int column, int height, int width)
		{
			instance = null;
			offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			pitch = 0;
		}

		public Memory2D(MemoryManager<T> memoryManager, int height, int width)
		{
			instance = null;
			offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			pitch = 0;
		}

		public Memory2D(MemoryManager<T> memoryManager, int offset, int height, int width, int pitch)
		{
			instance = null;
			this.offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			this.pitch = 0;
		}

		internal Memory2D([Nullable(new byte[] { 0, 1 })] Memory<T> memory, int height, int width)
		{
			instance = null;
			offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			pitch = 0;
		}

		internal Memory2D([Nullable(new byte[] { 0, 1 })] Memory<T> memory, int offset, int height, int width, int pitch)
		{
			instance = null;
			this.offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			this.pitch = 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private Memory2D(object instance, IntPtr offset, int height, int width, int pitch)
		{
			this.instance = null;
			this.offset = (IntPtr)0;
			this.height = 0;
			this.width = 0;
			this.pitch = 0;
		}

		public static Memory2D<T> DangerousCreate(object instance, ref T value, int height, int width, int pitch)
		{
			return default(Memory2D<T>);
		}

		public Memory2D<T> Slice(int row, int column, int height, int width)
		{
			return default(Memory2D<T>);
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

		public bool TryGetMemory([Nullable(new byte[] { 0, 1 })] out Memory<T> memory)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			memory = default(Memory<T>);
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

		public bool Equals([Nullable(new byte[] { 0, 1 })] Memory2D<T> other)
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

		public static implicit operator Memory2D<T>([Nullable(new byte[] { 2, 1 })] T[,] array)
		{
			return default(Memory2D<T>);
		}
	}
}
