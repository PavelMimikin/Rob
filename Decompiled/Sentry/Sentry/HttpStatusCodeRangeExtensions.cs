using System.Collections.Generic;
using System.Net;

namespace Sentry;

internal static class HttpStatusCodeRangeExtensions
{
	internal static bool ContainsStatusCode(this IEnumerable<HttpStatusCodeRange> ranges, int statusCode)
	{
		return false;
	}

	internal static bool ContainsStatusCode(this IEnumerable<HttpStatusCodeRange> ranges, HttpStatusCode statusCode)
	{
		return false;
	}
}
