using System;
using System.Diagnostics.CodeAnalysis;
using Framework.Value.Values;

namespace Framework.Value.Decoder;

public interface IDecoder
{
	IValue Decode(ReadOnlySpan<byte> data);

	bool TryDecode(ReadOnlySpan<byte> data, [MaybeNullWhen(false)] out IValue value);
}
