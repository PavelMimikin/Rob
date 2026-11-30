namespace System.Text.Json
{
	internal sealed class JsonCamelCaseNamingPolicy : JsonNamingPolicy
	{
		public override string ConvertName(string name)
		{
			return null;
		}

		private static void FixCasing(Span<char> chars)
		{
		}
	}
}
