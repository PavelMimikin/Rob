using System;
using System.Diagnostics.CodeAnalysis;
using Framework.Value.Values;

namespace Framework.Value.Decoder;

public abstract class Decoder : IDecoder
{
	public abstract IValue Decode(ReadOnlySpan<byte> data);

	public bool TryDecode(ReadOnlySpan<byte> data, [MaybeNullWhen(false)] out IValue value)
	{
		value = null;
		return false;
	}
}
