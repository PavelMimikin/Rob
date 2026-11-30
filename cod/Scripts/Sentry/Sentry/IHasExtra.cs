using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	public interface IHasExtra
	{
		[Nullable(new byte[] { 1, 1, 2 })]
		IReadOnlyDictionary<string, object> Extra { get; }

		void SetExtra(string key, [Nullable(2)] object value);
	}
}
