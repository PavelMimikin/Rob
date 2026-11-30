using System.Net.Http;
using System.Runtime.CompilerServices;
using Sentry.Http;

namespace Sentry.Internal.Http
{
	internal class DefaultSentryHttpClientFactory : ISentryHttpClientFactory
	{
		[NullableContext(1)]
		public HttpClient Create(SentryOptions options)
		{
			return null;
		}

		[NullableContext(1)]
		private static bool SupportsAutomaticDecompression(HttpClientHandler handler)
		{
			return false;
		}
	}
}
