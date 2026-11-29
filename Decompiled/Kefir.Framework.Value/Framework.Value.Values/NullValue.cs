using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Framework.Value.Stream;

namespace Framework.Value.Values;

public class NullValue : Value
{
	public static readonly NullValue Instance;

	public override IValue this[string key] => null;

	public override IValue this[IValue key] => null;

	public override IEnumerable<string> Keys => null;

	public override int Count => 0;

	public override bool IsNull => false;

	private NullValue()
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

	public override IReadOnlyList<IValue> AsList()
	{
		return null;
	}

	public override bool TryAsList([MaybeNullWhen(false)] out IReadOnlyList<IValue> values)
	{
		values = null;
		return false;
	}

	public override IEnumerable<KeyValuePair<string, IValue>> AsDictionary()
	{
		return null;
	}

	public override IEnumerable<KeyValuePair<string, IValue>> TryAsDictionary()
	{
		return null;
	}

	public override IEnumerable<KeyValuePair<IValue, IValue>> AsMap()
	{
		return null;
	}

	public override IEnumerable<KeyValuePair<IValue, IValue>> TryAsMap()
	{
		return null;
	}

	public override IValue TryGetNode(string key)
	{
		return null;
	}

	public override IValue TryGetNode(IValue key)
	{
		return null;
	}

	public override bool TryGetValue(string key, [MaybeNullWhen(false)] out IValue value)
	{
		value = null;
		return false;
	}

	public override bool TryGetValue(IValue key, [MaybeNullWhen(false)] out IValue value)
	{
		value = null;
		return false;
	}

	public override bool Contains(string key)
	{
		return false;
	}

	public override bool Contains(IValue key)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	public override void Write(IStream stream)
	{
	}
}
