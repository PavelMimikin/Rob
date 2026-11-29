using System;

namespace Sentry.Internal;

internal readonly struct DiscardReasonWithCategory : IEquatable<DiscardReasonWithCategory>, IComparable<DiscardReasonWithCategory>, IComparable
{
	public DiscardReason Reason { get; } = default;

	public DataCategory Category { get; } = default;

	public DiscardReasonWithCategory(string reason, string category)
	{
	}

	public DiscardReasonWithCategory(DiscardReason reason, DataCategory category)
	{
	}

	public int CompareTo(DiscardReasonWithCategory other)
	{
		return 0;
	}

	public int CompareTo(object? obj)
	{
		return 0;
	}

	public bool Equals(DiscardReasonWithCategory other)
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
