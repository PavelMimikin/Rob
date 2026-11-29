using System.Net.Http;

namespace Sentry;

internal abstract class SentryFailedRequestHandler : ISentryFailedRequestHandler
{
	protected IHub Hub { get; }

	protected SentryOptions Options { get; }

	internal SentryFailedRequestHandler(IHub hub, SentryOptions options)
	{
	}

	protected internal abstract void DoEnsureSuccessfulResponse(HttpRequestMessage request, HttpResponseMessage response);

	public void HandleResponse(HttpResponseMessage response)
	{
	}
}
