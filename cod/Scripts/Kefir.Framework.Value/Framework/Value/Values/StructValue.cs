using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Framework.Value.Values
{
	[NullableContext(1)]
	[Nullable(new byte[] { 0, 1 })]
	public abstract class StructValue<T> : EquatableValue<T> where T : IEquatable<T>
	{
		protected StructValue(T value)
			: base(default(T))
		{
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

		public override bool TryAsString(out string value)
		{
			value = null;
			return false;
		}

		public override bool TryAsByteArray([MaybeNullWhen(false)] out byte[] bytes)
		{
			bytes = null;
			return false;
		}
	}
}
