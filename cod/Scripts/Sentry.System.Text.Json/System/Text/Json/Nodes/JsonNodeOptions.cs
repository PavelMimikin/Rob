using System.Runtime.CompilerServices;

namespace System.Text.Json.Nodes
{
	internal struct JsonNodeOptions
	{
		public bool PropertyNameCaseInsensitive
		{
			[IsReadOnly]
			get;
			set; }
	}
}
