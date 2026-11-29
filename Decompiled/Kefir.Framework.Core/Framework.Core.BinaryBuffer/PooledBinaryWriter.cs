using System;
using System.Buffers;

namespace Framework.Core.BinaryBuffer;

public ref struct PooledBinaryWriter
{
	private readonly ArrayPool<byte> _pool = null;

	private byte[]? _array = null;

	private Span<byte> _span = default;

	private int _position = 0;

	public PooledBinaryWriter(int size)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
	}

	public PooledBinaryWriter(ArrayPool<byte> pool, int size)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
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
