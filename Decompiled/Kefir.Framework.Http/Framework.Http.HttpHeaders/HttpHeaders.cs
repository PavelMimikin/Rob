using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;

namespace Framework.Http.HttpHeaders;

public class HttpHeaders : IHttpHeaders
{
	private readonly HttpResponseHeaders _headers;

	private readonly HttpContentHeaders _contentHeaders;

	public HttpHeaders(HttpResponseHeaders headers, HttpContentHeaders contentHeaders)
	{
	}

	public bool TryGetValues(string name, [MaybeNullWhen(false)] out IEnumerable<string> values)
	{
		values = null;
		return false;
	}
}
