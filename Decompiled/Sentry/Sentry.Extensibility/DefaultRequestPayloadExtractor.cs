namespace Sentry.Extensibility;

public class DefaultRequestPayloadExtractor : BaseRequestPayloadExtractor
{
	protected override bool IsSupported(IHttpRequest request)
	{
		return false;
	}

	protected override object DoExtractPayLoad(IHttpRequest request)
	{
		return null;
	}
}
