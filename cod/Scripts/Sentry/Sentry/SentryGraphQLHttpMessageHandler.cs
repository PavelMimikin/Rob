using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public class SentryGraphQLHttpMessageHandler : SentryMessageHandler
	{
		private readonly IHub _hub;

		[Nullable(2)]
		private readonly SentryOptions _options;

		[Nullable(2)]
		private readonly ISentryFailedRequestHandler _failedRequestHandler;

		internal const string GraphQlOrigin = "auto.graphql";

		[NullableContext(2)]
		public SentryGraphQLHttpMessageHandler(HttpMessageHandler innerHandler = null, IHub hub = null)
		{
		}

		[NullableContext(2)]
		internal SentryGraphQLHttpMessageHandler(IHub hub, SentryOptions options, HttpMessageHandler innerHandler = null, ISentryFailedRequestHandler failedRequestHandler = null)
		{
		}

		protected internal override ISpan ProcessRequest(HttpRequestMessage request, string method, string url)
		{
			return null;
		}

		protected internal override void HandleResponse(HttpResponseMessage response, [Nullable(2)] ISpan span, string method, string url)
		{
		}

		[NullableContext(2)]
		private string GetSpanDescriptionOrDefault(GraphQLRequestContent graphqlInfo, HttpStatusCode statusCode)
		{
			return null;
		}

		private void AddIfExists(Dictionary<string, string> breadcrumbData, string key, [Nullable(2)] string value)
		{
		}
	}
}
