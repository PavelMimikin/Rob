using System;

namespace Sentry;

public readonly struct MeasurementUnit : IEquatable<MeasurementUnit>
{
	public enum Duration
	{
		Nanosecond,
		Microsecond,
		Millisecond,
		Second,
		Minute,
		Hour,
		Day,
		Week
	}

	public enum Fraction
	{
		Ratio,
		Percent
	}

	public enum Information
	{
		Bit,
		Byte,
		Kilobyte,
		Kibibyte,
		Megabyte,
		Mebibyte,
		Gigabyte,
		Gibibyte,
		Terabyte,
		Tebibyte,
		Petabyte,
		Pebibyte,
		Exabyte,
		Exbibyte
	}

	private readonly Enum? _unit = null;

	private readonly string? _name = null;

	public static MeasurementUnit None;

	private MeasurementUnit(Enum unit)
	{
	}

	private MeasurementUnit(string name)
	{
	}

	public static MeasurementUnit Custom(string name)
	{
		return default;
	}

	internal static MeasurementUnit Parse(string? name)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	internal string? ToNullableString()
	{
		return null;
	}

	public bool Equals(MeasurementUnit other)
	{
		return false;
	}

	public override bool Equals(object? obj)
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
		return default;
	}

	public static implicit operator MeasurementUnit(Fraction unit)
	{
		return default;
	}

	public static implicit operator MeasurementUnit(Information unit)
	{
		return default;
	}
}
