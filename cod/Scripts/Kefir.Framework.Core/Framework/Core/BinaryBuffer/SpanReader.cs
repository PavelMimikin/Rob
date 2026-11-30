using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Framework.Core.BinaryBuffer
{
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
	public struct SpanReader
	{
		private readonly ReadOnlySpan<byte> _span;

		private int _position;

		public SpanReader(ReadOnlySpan<byte> span)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			_span = default(ReadOnlySpan<byte>);
			_position = 0;
		}

		public bool TryReadByte(out byte value)
		{
			value = default(byte);
			return false;
		}

		public bool TryReadInt(out int value)
		{
			value = default(int);
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public bool TryReadString([MaybeNullWhen(false)] out string value)
		{
			value = null;
			return false;
		}

		public ReadOnlySpan<byte> ReadRest()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<byte>);
		}
	}
}
