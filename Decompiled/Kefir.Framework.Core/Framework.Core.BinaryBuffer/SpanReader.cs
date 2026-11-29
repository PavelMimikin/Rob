using System;
using System.Diagnostics.CodeAnalysis;

namespace Framework.Core.BinaryBuffer;

public ref struct SpanReader(ReadOnlySpan<byte> span)
{
	private readonly ReadOnlySpan<byte> _span = default;

	private int _position = 0;

	public bool TryReadByte(out byte value)
	{
		value = default;
		return false;
	}

	public bool TryReadInt(out int value)
	{
		value = default;
		return false;
	}

	public bool TryReadString([MaybeNullWhen(false)] out string value)
	{
		value = null;
		return false;
	}

	public ReadOnlySpan<byte> ReadRest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}
