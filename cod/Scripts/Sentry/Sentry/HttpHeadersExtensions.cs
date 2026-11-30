using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using Sentry.Internal;

namespace Sentry
{
	internal static class HttpHeadersExtensions
	{
		[NullableContext(1)]
		internal static string GetCookies(this HttpHeaders headers)
		{
			return null;
		}

		[NullableContext(2)]
		internal static RedactedHeaders ToRedactedHeaders([Nullable(new byte[] { 2, 1, 2 })] this Dictionary<string, string> headers)
		{
			return null;
		}
	}
}
