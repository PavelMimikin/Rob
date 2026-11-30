using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
	public sealed class JsonIgnoreAttribute : JsonAttribute
	{
		[CompilerGenerated]
		private JsonIgnoreCondition _003CCondition_003Ek__BackingField;

		public JsonIgnoreCondition Condition
		{
			[CompilerGenerated]
			get
			{
				return _003CCondition_003Ek__BackingField;
			}
		}
	}
}
