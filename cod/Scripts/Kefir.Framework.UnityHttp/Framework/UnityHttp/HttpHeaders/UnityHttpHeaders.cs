using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Http.HttpHeaders;

namespace Framework.UnityHttp.HttpHeaders
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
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
}
