using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HasExtraExtensions
	{
		[NullableContext(1)]
		public static void SetExtras(this IHasExtra hasExtra, [Nullable(new byte[] { 1, 0, 1, 2 })] IEnumerable<KeyValuePair<string, object>> values)
		{
		}
	}
}
