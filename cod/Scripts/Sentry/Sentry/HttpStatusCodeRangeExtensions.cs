using System.Collections.Generic;
using System.Net;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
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
}
