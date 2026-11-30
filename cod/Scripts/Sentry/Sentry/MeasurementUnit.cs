using System;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[IsReadOnly]
	public struct MeasurementUnit : IEquatable<MeasurementUnit>
	{
		public enum Duration
		{
			Nanosecond = 0,
			Microsecond = 1,
			Millisecond = 2,
			Second = 3,
			Minute = 4,
			Hour = 5,
			Day = 6,
			Week = 7
		}

		public enum Fraction
		{
			Ratio = 0,
			Percent = 1
		}

		public enum Information
		{
			Bit = 0,
			Byte = 1,
			Kilobyte = 2,
			Kibibyte = 3,
			Megabyte = 4,
			Mebibyte = 5,
			Gigabyte = 6,
			Gibibyte = 7,
			Terabyte = 8,
			Tebibyte = 9,
			Petabyte = 10,
			Pebibyte = 11,
			Exabyte = 12,
			Exbibyte = 13
		}

		[Nullable(2)]
		private readonly Enum _unit;

		[Nullable(2)]
		private readonly string _name;

		public static MeasurementUnit None;

		[NullableContext(1)]
		private MeasurementUnit(Enum unit)
		{
			_unit = null;
			_name = null;
		}

		[NullableContext(1)]
		private MeasurementUnit(string name)
		{
			_unit = null;
			_name = null;
		}

		[NullableContext(1)]
		public static MeasurementUnit Custom(string name)
		{
			return default(MeasurementUnit);
		}

		[NullableContext(2)]
		internal static MeasurementUnit Parse(string name)
		{
			return default(MeasurementUnit);
		}

		[NullableContext(1)]
		public override string ToString()
		{
			return null;
		}

		[NullableContext(2)]
		internal string ToNullableString()
		{
			return null;
		}

		public bool Equals(MeasurementUnit other)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(MeasurementUnit left, MeasurementUnit right)
		{
			return false;
		}

		public static bool operator !=(MeasurementUnit left, MeasurementUnit right)
		{
			return false;
		}

		public static implicit operator MeasurementUnit(Duration unit)
		{
			return default(MeasurementUnit);
		}

		public static implicit operator MeasurementUnit(Fraction unit)
		{
			return default(MeasurementUnit);
		}

		public static implicit operator MeasurementUnit(Information unit)
		{
			return default(MeasurementUnit);
		}
	}
}
