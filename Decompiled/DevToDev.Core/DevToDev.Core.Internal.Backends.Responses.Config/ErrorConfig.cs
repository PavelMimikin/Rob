namespace DevToDev.Core.Internal.Backends.Responses.Config;

internal sealed class ErrorConfig : BaseConfig
{
	public string Json { get; }

	public string Error { get; }

	public int StatusCode { get; }

	public string StatusCodeDescription { get; }

	public ErrorConfig(string json, string error, int statusCode, string statusCodeDescription)
	{
	}
}
