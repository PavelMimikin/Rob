using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Value.Values;

namespace Framework.Value.Decoder
{
	public interface IDecoder
	{
		IValue Decode(ReadOnlySpan<byte> data);

		bool TryDecode(ReadOnlySpan<byte> data, [Nullable(1)][MaybeNullWhen(false)] out IValue value);
	}
}
