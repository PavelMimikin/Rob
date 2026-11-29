using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Backends.Responses.Config;

internal sealed class ExcludeEvents
{
	public bool All { get; private set; }

	public long? Version { get; private set; }

	public IReadOnlyDictionary<string, IReadOnlyList<object>> Events { get; }

	public ExcludeEvents()
	{
	}

	public ExcludeEvents(string json)
	{
	}

	public JObject GetJson()
	{
		return null;
	}
}
