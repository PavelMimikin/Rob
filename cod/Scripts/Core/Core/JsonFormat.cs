using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Framework.Value.Format;
using Framework.Value.Values;

namespace Core
{
	public class JsonFormat : IFormat
	{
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

		private static IValue ReadValue(JsonElement element)
		{
			return null;
		}
	}
}
