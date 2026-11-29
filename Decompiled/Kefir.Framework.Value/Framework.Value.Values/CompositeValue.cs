using System.Diagnostics.CodeAnalysis;

namespace Framework.Value.Values;

public abstract class CompositeValue : Value
{
	public override bool IsNull => false;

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

	public override bool TryAsString([MaybeNullWhen(false)] out string value)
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
