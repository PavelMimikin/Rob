using System;

namespace Framework.Core.Maybe;

public static class Maybe
{
	public static Maybe<T> Just<T>(T value) where T : notnull
	{
		return default;
	}
}
public readonly struct Maybe<T> : IEquatable<Maybe<T>> where T : notnull
{
	private readonly T _value = default;

	public static Maybe<T> Nothing => default;

	public T AsJust => default;

	public bool IsNothing => false;

	public bool IsJust { get; } = false;

	private Maybe(T value)
	{
	}

	public static Maybe<T> Just(T value)
	{
		return default;
	}

	public bool Equals(Maybe<T> other)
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

	public override string ToString()
	{
		return null;
	}

	public static bool operator ==(Maybe<T> first, Maybe<T> second)
	{
		return false;
	}

	public static bool operator !=(Maybe<T> first, Maybe<T> second)
	{
		return false;
	}
}
