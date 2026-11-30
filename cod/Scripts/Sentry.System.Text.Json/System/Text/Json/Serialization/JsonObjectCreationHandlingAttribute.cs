using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface, AllowMultiple = false)]
	internal sealed class JsonObjectCreationHandlingAttribute : JsonAttribute
	{
		[CompilerGenerated]
		private readonly JsonObjectCreationHandling _003CHandling_003Ek__BackingField;

		public JsonObjectCreationHandling Handling
		{
			[CompilerGenerated]
			get
			{
				return _003CHandling_003Ek__BackingField;
			}
		}

		public JsonObjectCreationHandlingAttribute(JsonObjectCreationHandling handling)
		{
		}
	}
}
