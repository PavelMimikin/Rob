using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Value.Values;

namespace Framework.Value.Format
{
	public interface IFormat
	{
		[NullableContext(1)]
		void Encode(IValue value, IBufferWriter<byte> buffer);

		IValue Decode(ReadOnlySpan<byte> data);

		bool TryDecode(ReadOnlySpan<byte> data, [Nullable(1)][MaybeNullWhen(false)] out IValue value);
	}
}
