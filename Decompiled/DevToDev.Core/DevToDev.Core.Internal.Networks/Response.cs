namespace DevToDev.Core.Internal.Networks;

public sealed class Response
{
	public ResponseStatusCode StatusCode { get; }

	public int StatusCodeValue { get; }

	public string StatusCodeDescription { get; }

	public string ContentAsString { get; }

	public byte[] ContentAsBytes { get; }

	public Response(int statusCode, string statusCodeDescription, string contentAsString, byte[] contentAsBytes)
	{
	}
}
