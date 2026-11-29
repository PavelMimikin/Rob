using System;
using System.Collections.Generic;

namespace Sentry.Internal.Http;

internal class RateLimit
{
	public IReadOnlyList<RateLimitCategory> Categories { get; }

	public IReadOnlyList<string>? Namespaces { get; }

	internal bool IsDefaultNamespace => false;

	public TimeSpan RetryAfter { get; }

	public RateLimit(TimeSpan retryAfter, IReadOnlyList<RateLimitCategory> categories, IReadOnlyList<string>? namespaces = null)
	{
	}

	public static RateLimit Parse(string rateLimitEncoded)
	{
		return null;
	}

	public static IEnumerable<RateLimit> ParseMany(string rateLimitsEncoded)
	{
		return null;
	}
}
