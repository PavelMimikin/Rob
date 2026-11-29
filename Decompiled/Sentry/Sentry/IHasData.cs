using System.Collections.Generic;

namespace Sentry;

public interface IHasData
{
	IReadOnlyDictionary<string, object?> Data { get; }

	void SetData(string key, object? value);
}
