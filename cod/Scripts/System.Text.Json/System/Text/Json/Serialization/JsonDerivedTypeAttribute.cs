using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
	public class JsonDerivedTypeAttribute : JsonAttribute
	{
		[CompilerGenerated]
		private readonly Type _003CDerivedType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly object _003CTypeDiscriminator_003Ek__BackingField;

		public Type DerivedType
		{
			[CompilerGenerated]
			get
			{
				return _003CDerivedType_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public object TypeDiscriminator
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CTypeDiscriminator_003Ek__BackingField;
			}
		}

		public JsonDerivedTypeAttribute(Type derivedType, string typeDiscriminator)
		{
		}
	}
}
