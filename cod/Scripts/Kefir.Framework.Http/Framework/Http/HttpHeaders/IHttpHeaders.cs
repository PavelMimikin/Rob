using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Framework.Http.HttpHeaders
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IHttpHeaders
	{
		bool TryGetValues(string name, [MaybeNullWhen(false)] out IEnumerable<string> values);
	}
}
