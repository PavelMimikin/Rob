namespace Sentry.Extensibility;

public abstract class BaseRequestPayloadExtractor : IRequestPayloadExtractor
{
	public object ExtractPayload(IHttpRequest request)
	{
		return null;
	}

	protected abstract bool IsSupported(IHttpRequest request);

	protected abstract object DoExtractPayLoad(IHttpRequest request);
}
