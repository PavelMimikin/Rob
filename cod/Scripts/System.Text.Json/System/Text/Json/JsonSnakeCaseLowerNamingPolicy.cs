namespace System.Text.Json
{
	internal sealed class JsonSnakeCaseLowerNamingPolicy : JsonSeparatorNamingPolicy
	{
		public JsonSnakeCaseLowerNamingPolicy()
			: base(false, '\0')
		{
		}
	}
}
