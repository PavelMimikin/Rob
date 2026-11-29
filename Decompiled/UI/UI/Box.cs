using System;

namespace UI;

internal class Box<T> : ILocalizationArgument<T>, IFormattable, IBox
{
	private T _value;

	public T Value => default;

	object IBox.Value => null;

	public bool SetValue(T value)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return null;
	}

	bool IBox.TryAsConvertible(out IConvertible convertible)
	{
		convertible = null;
		return false;
	}
}
