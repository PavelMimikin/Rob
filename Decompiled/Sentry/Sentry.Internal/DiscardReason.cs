using System;

namespace Sentry.Internal;

internal readonly struct DiscardReason : IEnumeration<DiscardReason>, IEquatable<DiscardReason>, IComparable<DiscardReason>, IEnumeration, IComparable
{
	public static DiscardReason BeforeSend;

	public static DiscardReason BufferOverflow;

	public static DiscardReason CacheOverflow;

	public static DiscardReason EventProcessor;

	public static DiscardReason NetworkError;

	public static DiscardReason QueueOverflow;

	public static DiscardReason SendError;

	public static DiscardReason RateLimitBackoff;

	public static DiscardReason SampleRate;

	public static DiscardReason Backpressure;

	private readonly string _value = null;

	string IEnumeration.Value => null;

	public DiscardReason(string value)
	{
	}

	public DiscardReasonWithCategory WithCategory(DataCategory category)
	{
		return default;
	}

	public int CompareTo(DiscardReason other)
	{
		return 0;
	}

	public int CompareTo(object? obj)
	{
		return 0;
	}

	public bool Equals(DiscardReason other)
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
