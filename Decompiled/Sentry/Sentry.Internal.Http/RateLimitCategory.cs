using System;
using Sentry.Protocol.Envelopes;

namespace Sentry.Internal.Http;

internal class RateLimitCategory : IEquatable<RateLimitCategory>
{
	public string Name { get; }

	public bool IsMatchAll => false;

	public RateLimitCategory(string name)
	{
	}

	public bool Matches(EnvelopeItem item)
	{
		return false;
	}

	public bool Equals(RateLimitCategory? other)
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
}
