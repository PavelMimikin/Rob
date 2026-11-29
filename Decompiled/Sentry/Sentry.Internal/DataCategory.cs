using System;

namespace Sentry.Internal;

internal readonly struct DataCategory : IEnumeration<DataCategory>, IEquatable<DataCategory>, IComparable<DataCategory>, IEnumeration, IComparable
{
	public static DataCategory Attachment;

	public static DataCategory Default;

	public static DataCategory Error;

	public static DataCategory Feedback;

	public static DataCategory Internal;

	public static DataCategory Security;

	public static DataCategory Session;

	public static DataCategory Span;

	public static DataCategory Transaction;

	public static DataCategory Profile;

	private readonly string _value = null;

	string IEnumeration.Value => null;

	public DataCategory(string value)
	{
	}

	public int CompareTo(DataCategory other)
	{
		return 0;
	}

	public int CompareTo(object? obj)
	{
		return 0;
	}

	public bool Equals(DataCategory other)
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
}
