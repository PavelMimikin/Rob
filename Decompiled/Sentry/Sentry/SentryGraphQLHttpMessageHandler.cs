using System.Collections.Generic;
using System.Net;
using System.Net.Http;

namespace Sentry;

public class SentryGraphQLHttpMessageHandler : SentryMessageHandler
{
	private readonly IHub _hub;

	private readonly SentryOptions? _options;

	private readonly ISentryFailedRequestHandler? _failedRequestHandler;

	internal const string GraphQlOrigin = "auto.graphql";

	public SentryGraphQLHttpMessageHandler(HttpMessageHandler? innerHandler = null, IHub? hub = null)
	{
	}

	internal SentryGraphQLHttpMessageHandler(IHub? hub, SentryOptions? options, HttpMessageHandler? innerHandler = null, ISentryFailedRequestHandler? failedRequestHandler = null)
	{
	}

	protected internal override ISpan ProcessRequest(HttpRequestMessage request, string method, string url)
	{
		return null;
	}

	protected internal override void HandleResponse(HttpResponseMessage response, ISpan? span, string method, string url)
	{
	}

	private string? GetSpanDescriptionOrDefault(GraphQLRequestContent? graphqlInfo, HttpStatusCode statusCode)
	{
		return null;
	}

	private void AddIfExists(Dictionary<string, string> breadcrumbData, string key, string? value)
	{
	}
}
