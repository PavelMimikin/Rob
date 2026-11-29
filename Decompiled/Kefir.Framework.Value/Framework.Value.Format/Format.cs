using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using Framework.Value.Decoder;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Value.Format;

public class Format : IFormat
{
	private readonly IDecoder _decoder;

	private readonly Func<IBufferWriter<byte>, IStream> _streamFactory;

	public Format(IDecoder decoder, Func<IBufferWriter<byte>, IStream> streamFactory)
	{
	}

	public void Encode(IValue value, IBufferWriter<byte> buffer)
	{
	}

	public IValue Decode(ReadOnlySpan<byte> data)
	{
		return null;
	}

	public bool TryDecode(ReadOnlySpan<byte> data, [MaybeNullWhen(false)] out IValue value)
	{
		value = null;
		return false;
	}
}
