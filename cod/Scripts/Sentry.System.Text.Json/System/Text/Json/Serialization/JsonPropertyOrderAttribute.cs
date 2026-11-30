using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
	internal sealed class JsonPropertyOrderAttribute : JsonAttribute
	{
		[CompilerGenerated]
		private readonly int _003COrder_003Ek__BackingField;

		public int Order
		{
			[CompilerGenerated]
			get
			{
				return _003COrder_003Ek__BackingField;
			}
		}

		public JsonPropertyOrderAttribute(int order)
		{
		}
	}
}
