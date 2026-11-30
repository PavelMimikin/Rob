using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public class JsonStringEnumMemberNameAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CName_003Ek__BackingField;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public JsonStringEnumMemberNameAttribute(string name)
		{
		}
	}
}
