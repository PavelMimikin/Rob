using System.Runtime.CompilerServices;

namespace System.Text.Json.Nodes
{
	public struct JsonNodeOptions
	{
		public bool PropertyNameCaseInsensitive
		{
			[IsReadOnly]
			get;
			set; }
	}
}
