using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Value.Values;

namespace Framework.Value.Decoder
{
	public abstract class Decoder : IDecoder
	{
		public abstract IValue Decode(ReadOnlySpan<byte> data);

		public bool TryDecode(ReadOnlySpan<byte> data, [Nullable(1)][MaybeNullWhen(false)] out IValue value)
		{
			value = null;
			return false;
		}
	}
}
