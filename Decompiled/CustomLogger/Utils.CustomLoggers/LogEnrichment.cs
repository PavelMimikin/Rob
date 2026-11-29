using System.Collections.Generic;

namespace Utils.CustomLoggers;

public readonly struct LogEnrichment
{
	public string[] Fingerprints { get; } = null;

	public Dictionary<string, object> Parameters { get; } = null;

	public LogEnrichment(string[] fingerprints)
	{
	}

	public LogEnrichment(params (string key, object value)[] parameters)
	{
	}

	public LogEnrichment(string[] fingerprints, params (string key, object value)[] parameters)
	{
	}
}
