using System.Net.Http;
using System.Runtime.CompilerServices;

namespace Sentry.Http
{
	[NullableContext(1)]
	public interface ISentryHttpClientFactory
	{
		HttpClient Create(SentryOptions options);
	}
}
