using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;

namespace Framework.Http.HttpHeaders
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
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
}
