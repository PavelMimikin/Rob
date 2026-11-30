using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	public interface IHasTags
	{
		IReadOnlyDictionary<string, string> Tags { get; }

		void SetTag(string key, string value);

		void UnsetTag(string key);
	}
}
