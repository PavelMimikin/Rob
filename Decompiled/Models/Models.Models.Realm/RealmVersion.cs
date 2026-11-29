using System;
using References.Attributes;

namespace Models.Models.Realm;

[BinarySerializable]
public readonly struct RealmVersion(int value) : IComparable<RealmVersion>, IEquatable<RealmVersion>
{
	public const int EmptyRaw = -1;

	public const int MinRaw = -1;

	public const int MaxRaw = int.MaxValue;

	public static readonly RealmVersion Empty;

	public static readonly RealmVersion Min;

	public static readonly RealmVersion Max;

	public int Value { get; } = 0;

	public int CompareTo(RealmVersion other)
	{
		return 0;
	}

	public bool Equals(RealmVersion other)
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

	public static bool operator ==(RealmVersion left, RealmVersion right)
	{
		return false;
	}

	public static bool operator !=(RealmVersion left, RealmVersion right)
	{
		return false;
	}

	public static bool operator <(RealmVersion left, RealmVersion right)
	{
		return false;
	}

	public static bool operator >(RealmVersion left, RealmVersion right)
	{
		return false;
	}

	public static bool operator <=(RealmVersion left, RealmVersion right)
	{
		return false;
	}

	public static bool operator >=(RealmVersion left, RealmVersion right)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
