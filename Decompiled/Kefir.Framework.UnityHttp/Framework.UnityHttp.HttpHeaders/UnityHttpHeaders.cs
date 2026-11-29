using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Framework.Http.HttpHeaders;

namespace Framework.UnityHttp.HttpHeaders;

public class UnityHttpHeaders : IHttpHeaders
{
	private readonly IReadOnlyDictionary<string, string> _headers;

	public UnityHttpHeaders(IReadOnlyDictionary<string, string> headers)
	{
	}

	public bool TryGetValues(string name, [MaybeNullWhen(false)] out IEnumerable<string> values)
	{
		values = null;
		return false;
	}
}
