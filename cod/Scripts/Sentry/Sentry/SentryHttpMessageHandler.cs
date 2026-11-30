using System.Net.Http;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public class SentryHttpMessageHandler : SentryMessageHandler
	{
		private readonly IHub _hub;

		[Nullable(2)]
		private readonly SentryOptions _options;

		[Nullable(2)]
		private readonly ISentryFailedRequestHandler _failedRequestHandler;

		internal const string HttpClientOrigin = "auto.http.client";

		internal const string HttpStartTimestampKey = "http.start_timestamp";

		internal const string HttpEndTimestampKey = "http.end_timestamp";

		internal const string RequestStartKey = "request_start";

		public SentryHttpMessageHandler()
		{
		}

		public SentryHttpMessageHandler(HttpMessageHandler innerHandler)
		{
		}

		public SentryHttpMessageHandler(IHub hub)
		{
		}

		public SentryHttpMessageHandler(HttpMessageHandler innerHandler, IHub hub)
		{
		}

		[NullableContext(2)]
		internal SentryHttpMessageHandler(IHub hub, SentryOptions options, HttpMessageHandler innerHandler = null, ISentryFailedRequestHandler failedRequestHandler = null)
		{
		}

		protected internal override ISpan ProcessRequest(HttpRequestMessage request, string method, string url)
		{
			return null;
		}

		protected internal override void HandleResponse(HttpResponseMessage response, [Nullable(2)] ISpan span, string method, string url)
		{
		}
	}
}
