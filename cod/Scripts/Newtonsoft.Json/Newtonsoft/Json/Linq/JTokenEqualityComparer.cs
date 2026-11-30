using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Linq
{
	public class JTokenEqualityComparer : IEqualityComparer<JToken>
	{
		[NullableContext(2)]
		public bool Equals(JToken x, JToken y)
		{
			return false;
		}

		[NullableContext(1)]
		public int GetHashCode(JToken obj)
		{
			return 0;
		}
	}
}
