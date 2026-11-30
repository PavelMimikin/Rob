using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Linq.JsonPath
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class BooleanQueryExpression : QueryExpression
	{
		public readonly object Left;

		[Nullable(2)]
		public readonly object Right;

		public BooleanQueryExpression(QueryOperator @operator, object left, [Nullable(2)] object right)
			: base(QueryOperator.None)
		{
		}

		private IEnumerable<JToken> GetResult(JToken root, JToken t, [Nullable(2)] object o)
		{
			return null;
		}

		public override bool IsMatch(JToken root, JToken t, [Nullable(2)] JsonSelectSettings settings)
		{
			return false;
		}

		private bool MatchTokens(JToken leftResult, JToken rightResult, [Nullable(2)] JsonSelectSettings settings)
		{
			return false;
		}

		private static bool RegexEquals(JValue input, JValue pattern, [Nullable(2)] JsonSelectSettings settings)
		{
			return false;
		}

		internal static bool EqualsWithStringCoercion(JValue value, JValue queryValue)
		{
			return false;
		}

		internal static bool EqualsWithStrictMatch(JValue value, JValue queryValue)
		{
			return false;
		}
	}
}
