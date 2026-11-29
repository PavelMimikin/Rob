namespace DevToDev.Core.Internal.Backends.Responses.Report;

internal class SuccessReportResult : BaseReportResult
{
	public int StatusCode { get; }

	public string StatusCodeDescription { get; }

	public SuccessReportResult(int statusCode, string statusCodeDescription)
	{
	}
}
