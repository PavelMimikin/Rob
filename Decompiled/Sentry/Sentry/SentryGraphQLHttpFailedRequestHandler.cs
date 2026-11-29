using System.Diagnostics.CodeAnalysis;
using System.Net.Http;

namespace Sentry;

internal class SentryGraphQLHttpFailedRequestHandler : SentryFailedRequestHandler
{
	private readonly IHub _hub;

	private readonly SentryOptions _options;

	internal const string MechanismType = "GraphqlInstrumentation";

	private readonly SentryHttpFailedRequestHandler _httpFailedRequestHandler;

	internal SentryGraphQLHttpFailedRequestHandler(IHub hub, SentryOptions options)
		: base(null, null)
	{
	}

	protected internal override void DoEnsureSuccessfulResponse([NotNull] HttpRequestMessage request, [NotNull] HttpResponseMessage response)
	{
	}
}
