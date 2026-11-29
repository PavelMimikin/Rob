using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Framework.Http.HttpHeaders;

public interface IHttpHeaders
{
	bool TryGetValues(string name, [MaybeNullWhen(false)] out IEnumerable<string> values);
}
