namespace System.Text.Json
{
	internal abstract class JsonSeparatorNamingPolicy : JsonNamingPolicy
	{
		private enum SeparatorState
		{
			NotStarted = 0,
			UppercaseLetter = 1,
			LowercaseLetterOrDigit = 2,
			SpaceSeparator = 3
		}

		private readonly bool _lowercase;

		private readonly char _separator;

		internal JsonSeparatorNamingPolicy(bool lowercase, char separator)
		{
		}

		public sealed override string ConvertName(string name)
		{
			return null;
		}

		private static string ConvertNameCore(char separator, bool lowercase, ReadOnlySpan<char> chars)
		{
			return null;
		}
	}
}
