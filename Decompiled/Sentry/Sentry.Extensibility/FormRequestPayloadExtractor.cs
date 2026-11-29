namespace Sentry.Extensibility;

public class FormRequestPayloadExtractor : BaseRequestPayloadExtractor
{
	private const string SupportedContentType = "application/x-www-form-urlencoded";

	protected override bool IsSupported(IHttpRequest request)
	{
		return false;
	}

	protected override object DoExtractPayLoad(IHttpRequest request)
	{
		return null;
	}
}
