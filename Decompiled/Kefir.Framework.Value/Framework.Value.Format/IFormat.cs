using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using Framework.Value.Values;

namespace Framework.Value.Format;

public interface IFormat
{
	void Encode(IValue value, IBufferWriter<byte> buffer);

	IValue Decode(ReadOnlySpan<byte> data);

	bool TryDecode(ReadOnlySpan<byte> data, [MaybeNullWhen(false)] out IValue value);
}
