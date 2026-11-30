using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Value.Decoder;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Value.Format
{
	public class Format : IFormat
	{
		[Nullable(1)]
		private readonly IDecoder _decoder;

		[Nullable(1)]
		private readonly Func<IBufferWriter<byte>, IStream> _streamFactory;

		[NullableContext(1)]
		public Format(IDecoder decoder, Func<IBufferWriter<byte>, IStream> streamFactory)
		{
		}

		[NullableContext(1)]
		public void Encode(IValue value, IBufferWriter<byte> buffer)
		{
		}

		public IValue Decode(ReadOnlySpan<byte> data)
		{
			return null;
		}

		public bool TryDecode(ReadOnlySpan<byte> data, [Nullable(1)][MaybeNullWhen(false)] out IValue value)
		{
			value = null;
			return false;
		}
	}
}
