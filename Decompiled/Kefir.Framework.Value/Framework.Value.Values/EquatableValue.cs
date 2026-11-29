using System;

namespace Framework.Value.Values;

public abstract class EquatableValue<T> : PrimitiveValue<T> where T : notnull, IEquatable<T>
{
	protected EquatableValue(T value)
		: base(default(T))
	{
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
