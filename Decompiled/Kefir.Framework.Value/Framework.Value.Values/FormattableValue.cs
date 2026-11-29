using System;

namespace Framework.Value.Values;

public abstract class FormattableValue<T> : StructValue<T> where T : notnull, IEquatable<T>, IFormattable
{
	protected FormattableValue(T value)
		: base(default(T))
	{
	}

	public override string AsString()
	{
		return null;
	}
}
