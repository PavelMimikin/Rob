using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Linq.JsonPath
{
	[NullableContext(2)]
	[Nullable(0)]
	internal abstract class PathFilter
	{
		[NullableContext(1)]
		public abstract IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, [Nullable(2)] JsonSelectSettings settings);

		protected static JToken GetTokenIndex([Nullable(1)] JToken t, JsonSelectSettings settings, int index)
		{
			return null;
		}

		protected static JToken GetNextScanValue([Nullable(1)] JToken originalParent, JToken container, JToken value)
		{
			return null;
		}
	}
}
