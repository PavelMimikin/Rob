namespace DevToDev.Core.Internal.Networks.TransportClient;

internal class HttpResponse
{
	public int StatusCode { get; }

	public string ReasonPhrase { get; }

	public string ContentAsString { get; }

	public byte[] ContentAsBytes { get; }

	public HttpResponse(int statusCode, string reasonPhrase, string contentAsString, byte[] contentAsBytes)
	{
	}
}
