using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[System.Runtime.CompilerServices.NullableContext(2)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public sealed class JsonSerializableAttribute : JsonAttribute
	{
		[CompilerGenerated]
		private string _003CTypeInfoPropertyName_003Ek__BackingField;

		public string TypeInfoPropertyName
		{
			[CompilerGenerated]
			set
			{
				_003CTypeInfoPropertyName_003Ek__BackingField = value;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public JsonSerializableAttribute(Type type)
		{
		}
	}
}
