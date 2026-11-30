using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	public interface IHasData
	{
		[Nullable(new byte[] { 1, 1, 2 })]
		IReadOnlyDictionary<string, object> Data { get; }

		void SetData(string key, [Nullable(2)] object value);
	}
}
