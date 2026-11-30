using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
	internal sealed class JsonNumberHandlingAttribute : JsonAttribute
	{
		[CompilerGenerated]
		private readonly JsonNumberHandling _003CHandling_003Ek__BackingField;

		public JsonNumberHandling Handling
		{
			[CompilerGenerated]
			get
			{
				return _003CHandling_003Ek__BackingField;
			}
		}

		public JsonNumberHandlingAttribute(JsonNumberHandling handling)
		{
		}
	}
}
