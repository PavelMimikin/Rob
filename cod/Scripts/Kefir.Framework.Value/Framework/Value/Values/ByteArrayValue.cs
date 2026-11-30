using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Value.Stream;

namespace Framework.Value.Values
{
	[NullableContext(1)]
	[Nullable(new byte[] { 0, 1 })]
	public class ByteArrayValue : PrimitiveValue<byte[]>
	{
		public ByteArrayValue(byte[] value)
			: base((byte[])null)
		{
		}

		public override bool AsBool()
		{
			return false;
		}

		public override byte AsByte()
		{
			return 0;
		}

		public override short AsShort()
		{
			return 0;
		}

		public override int AsInt()
		{
			return 0;
		}

		public override long AsLong()
		{
			return 0L;
		}

		public override float AsFloat()
		{
			return 0f;
		}

		public override double AsDouble()
		{
			return 0.0;
		}

		public override string AsString()
		{
			return null;
		}

		public override byte[] AsByteArray()
		{
			return null;
		}

		public override bool TryAsBool(out bool value)
		{
			value = default(bool);
			return false;
		}

		public override bool TryAsByte(out byte value)
		{
			value = default(byte);
			return false;
		}

		public override bool TryAsShort(out short value)
		{
			value = default(short);
			return false;
		}

		public override bool TryAsInt(out int value)
		{
			value = default(int);
			return false;
		}

		public override bool TryAsLong(out long value)
		{
			value = default(long);
			return false;
		}

		public override bool TryAsFloat(out float value)
		{
			value = default(float);
			return false;
		}

		public override bool TryAsDouble(out double value)
		{
			value = default(double);
			return false;
		}

		public override bool TryAsString([MaybeNullWhen(false)] out string value)
		{
			value = null;
			return false;
		}

		public override bool TryAsByteArray(out byte[] bytes)
		{
			bytes = null;
			return false;
		}

		public override void Write(IStream stream)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
