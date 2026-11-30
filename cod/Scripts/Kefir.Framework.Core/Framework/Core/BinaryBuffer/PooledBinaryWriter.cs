using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace Framework.Core.BinaryBuffer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
	public struct PooledBinaryWriter
	{
		private readonly ArrayPool<byte> _pool;

		[System.Runtime.CompilerServices.Nullable(2)]
		private byte[] _array;

		[System.Runtime.CompilerServices.Nullable(0)]
		private Span<byte> _span;

		private int _position;

		public PooledBinaryWriter(int size)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			_pool = null;
			_array = null;
			_span = default(Span<byte>);
			_position = 0;
		}

		public PooledBinaryWriter(ArrayPool<byte> pool, int size)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			_pool = null;
			_array = null;
			_span = default(Span<byte>);
			_position = 0;
		}

		public void WriteByte(byte value)
		{
		}

		public void WriteInt(int value)
		{
		}

		public void WriteString(string value)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public void WriteSpan(ReadOnlySpan<byte> span)
		{
		}

		public IMemoryOwner<byte> Detach()
		{
			return null;
		}

		public void Dispose()
		{
		}

		private void Clear()
		{
		}
	}
}
