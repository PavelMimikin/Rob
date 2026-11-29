using System.Net.Http;
using Sentry.Http;

namespace Sentry.Internal.Http;

internal class DefaultSentryHttpClientFactory : ISentryHttpClientFactory
{
	public HttpClient Create(SentryOptions options)
	{
		return null;
	}

	private static bool SupportsAutomaticDecompression(HttpClientHandler handler)
	{
		return false;
	}
}
