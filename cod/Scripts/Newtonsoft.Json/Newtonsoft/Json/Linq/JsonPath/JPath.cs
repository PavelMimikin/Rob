using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Linq.JsonPath
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class JPath
	{
		private static readonly char[] FloatCharacters;

		private readonly string _expression;

		[CompilerGenerated]
		private readonly List<PathFilter> _003CFilters_003Ek__BackingField;

		private int _currentIndex;

		public List<PathFilter> Filters
		{
			[CompilerGenerated]
			get
			{
				return _003CFilters_003Ek__BackingField;
			}
		}

		public JPath(string expression)
		{
		}

		private void ParseMain()
		{
		}

		private bool ParsePath(List<PathFilter> filters, int currentPartStartIndex, bool query)
		{
			return false;
		}

		private static PathFilter CreatePathFilter([Nullable(2)] string member, bool scan)
		{
			return null;
		}

		private PathFilter ParseIndexer(char indexerOpenChar, bool scan)
		{
			return null;
		}

		private PathFilter ParseArrayIndexer(char indexerCloseChar)
		{
			return null;
		}

		private void EatWhitespace()
		{
		}

		private PathFilter ParseQuery(char indexerCloseChar, bool scan)
		{
			return null;
		}

		private bool TryParseExpression([Nullable(new byte[] { 2, 1 })] out List<PathFilter> expressionPath)
		{
			expressionPath = null;
			return false;
		}

		private JsonException CreateUnexpectedCharacterException()
		{
			return null;
		}

		private object ParseSide()
		{
			return null;
		}

		private QueryExpression ParseExpression()
		{
			return null;
		}

		[NullableContext(2)]
		private bool TryParseValue(out object value)
		{
			value = null;
			return false;
		}

		private string ReadQuotedString()
		{
			return null;
		}

		private string ReadRegexString()
		{
			return null;
		}

		private bool Match(string s)
		{
			return false;
		}

		private QueryOperator ParseOperator()
		{
			return QueryOperator.None;
		}

		private PathFilter ParseQuotedField(char indexerCloseChar, bool scan)
		{
			return null;
		}

		private void EnsureLength(string message)
		{
		}

		internal IEnumerable<JToken> Evaluate(JToken root, JToken t, [Nullable(2)] JsonSelectSettings settings)
		{
			return null;
		}

		internal static IEnumerable<JToken> Evaluate(List<PathFilter> filters, JToken root, JToken t, [Nullable(2)] JsonSelectSettings settings)
		{
			return null;
		}
	}
}
