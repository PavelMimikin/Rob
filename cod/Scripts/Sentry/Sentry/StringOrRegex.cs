using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	[TypeConverter(typeof(StringOrRegexTypeConverter))]
	public class StringOrRegex
	{
		[Nullable(2)]
		internal readonly Regex _regex;

		[Nullable(2)]
		internal readonly string _string;

		public StringOrRegex(string stringOrRegex)
		{
		}

		public StringOrRegex(Regex regex)
		{
		}

		public static implicit operator StringOrRegex(string stringOrRegex)
		{
			return null;
		}

		public static implicit operator StringOrRegex(Regex regex)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
