namespace DevToDev.Core.Internal.Backends.Responses.Report;

internal class FailureReportResult : BaseReportResult
{
	public int StatusCode { get; }

	public string StatusCodeDescription { get; }

	public FailureReportResult(int statusCode, string statusCodeDescription)
	{
	}
}
