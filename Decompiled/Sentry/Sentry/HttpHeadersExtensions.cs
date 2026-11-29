using System.Collections.Generic;
using System.Net.Http.Headers;
using Sentry.Internal;

namespace Sentry;

internal static class HttpHeadersExtensions
{
	internal static string GetCookies(this HttpHeaders headers)
	{
		return null;
	}

	internal static RedactedHeaders? ToRedactedHeaders(this Dictionary<string, string?>? headers)
	{
		return null;
	}
}
