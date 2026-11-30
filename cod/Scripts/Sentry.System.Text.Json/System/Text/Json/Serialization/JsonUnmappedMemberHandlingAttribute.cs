using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, AllowMultiple = false, Inherited = false)]
	internal class JsonUnmappedMemberHandlingAttribute : JsonAttribute
	{
		[CompilerGenerated]
		private readonly JsonUnmappedMemberHandling _003CUnmappedMemberHandling_003Ek__BackingField;

		public JsonUnmappedMemberHandling UnmappedMemberHandling
		{
			[CompilerGenerated]
			get
			{
				return _003CUnmappedMemberHandling_003Ek__BackingField;
			}
		}

		public JsonUnmappedMemberHandlingAttribute(JsonUnmappedMemberHandling unmappedMemberHandling)
		{
		}
	}
}
