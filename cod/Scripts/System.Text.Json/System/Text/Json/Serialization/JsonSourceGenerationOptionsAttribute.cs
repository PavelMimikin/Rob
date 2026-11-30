using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[System.Runtime.CompilerServices.NullableContext(2)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class JsonSourceGenerationOptionsAttribute : JsonAttribute
	{
		[CompilerGenerated]
		private bool _003CAllowOutOfOrderMetadataProperties_003Ek__BackingField;

		[CompilerGenerated]
		private bool _003CAllowTrailingCommas_003Ek__BackingField;

		[CompilerGenerated]
		private Type[] _003CConverters_003Ek__BackingField;

		public bool AllowOutOfOrderMetadataProperties
		{
			[CompilerGenerated]
			set
			{
				_003CAllowOutOfOrderMetadataProperties_003Ek__BackingField = value;
			}
		}

		public bool AllowTrailingCommas
		{
			[CompilerGenerated]
			set
			{
				_003CAllowTrailingCommas_003Ek__BackingField = value;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		public Type[] Converters
		{
			[CompilerGenerated]
			[param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
			set
			{
				_003CConverters_003Ek__BackingField = value;
			}
		}
	}
}
