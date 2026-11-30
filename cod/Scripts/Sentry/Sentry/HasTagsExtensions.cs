using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HasTagsExtensions
	{
		[NullableContext(1)]
		public static void SetTags(this IHasTags hasTags, [Nullable(new byte[] { 1, 0, 1, 1 })] IEnumerable<KeyValuePair<string, string>> tags)
		{
		}
	}
}
