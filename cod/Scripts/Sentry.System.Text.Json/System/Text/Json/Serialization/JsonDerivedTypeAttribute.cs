using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
	internal class JsonDerivedTypeAttribute : JsonAttribute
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

		[Nullable(2)]
		public object TypeDiscriminator
		{
			[NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CTypeDiscriminator_003Ek__BackingField;
			}
		}

		public JsonDerivedTypeAttribute(Type derivedType)
		{
		}

		public JsonDerivedTypeAttribute(Type derivedType, string typeDiscriminator)
		{
		}

		public JsonDerivedTypeAttribute(Type derivedType, int typeDiscriminator)
		{
		}
	}
}
