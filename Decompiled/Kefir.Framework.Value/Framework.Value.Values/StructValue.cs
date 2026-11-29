using System;
using System.Diagnostics.CodeAnalysis;

namespace Framework.Value.Values;

public abstract class StructValue<T> : EquatableValue<T> where T : notnull, IEquatable<T>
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
		value = default;
		return false;
	}

	public override bool TryAsByte(out byte value)
	{
		value = default;
		return false;
	}

	public override bool TryAsShort(out short value)
	{
		value = default;
		return false;
	}

	public override bool TryAsInt(out int value)
	{
		value = default;
		return false;
	}

	public override bool TryAsLong(out long value)
	{
		value = default;
		return false;
	}

	public override bool TryAsFloat(out float value)
	{
		value = default;
		return false;
	}

	public override bool TryAsDouble(out double value)
	{
		value = default;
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
