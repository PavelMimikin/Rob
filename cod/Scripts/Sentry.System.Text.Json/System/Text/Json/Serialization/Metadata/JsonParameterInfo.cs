using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	internal abstract class JsonParameterInfo
	{
		[CompilerGenerated]
		private readonly bool _003CIgnoreNullTokensOnRead_003Ek__BackingField;

		[CompilerGenerated]
		private readonly JsonSerializerOptions _003COptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly byte[] _003CNameAsUtf8Bytes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly JsonNumberHandling? _003CNumberHandling_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Type _003CParameterType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CShouldDeserialize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly JsonPropertyInfo _003CMatchingProperty_003Ek__BackingField;

		public JsonConverter EffectiveConverter
		{
			get
			{
				return null;
			}
		}

		public object DefaultValue { get; protected set; }

		public bool IgnoreNullTokensOnRead
		{
			[CompilerGenerated]
			get
			{
				return _003CIgnoreNullTokensOnRead_003Ek__BackingField;
			}
		}

		public JsonSerializerOptions Options
		{
			[CompilerGenerated]
			get
			{
				return _003COptions_003Ek__BackingField;
			}
		}

		public byte[] NameAsUtf8Bytes
		{
			[CompilerGenerated]
			get
			{
				return _003CNameAsUtf8Bytes_003Ek__BackingField;
			}
		}

		public JsonNumberHandling? NumberHandling
		{
			[CompilerGenerated]
			get
			{
				return _003CNumberHandling_003Ek__BackingField;
			}
		}

		public int Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public JsonTypeInfo JsonTypeInfo
		{
			get
			{
				return null;
			}
		}

		public Type ParameterType
		{
			[CompilerGenerated]
			get
			{
				return _003CParameterType_003Ek__BackingField;
			}
		}

		public bool ShouldDeserialize
		{
			[CompilerGenerated]
			get
			{
				return _003CShouldDeserialize_003Ek__BackingField;
			}
		}

		public JsonPropertyInfo MatchingProperty
		{
			[CompilerGenerated]
			get
			{
				return _003CMatchingProperty_003Ek__BackingField;
			}
		}

		public JsonParameterInfo(JsonParameterInfoValues parameterInfoValues, JsonPropertyInfo matchingProperty)
		{
		}
	}
	internal sealed class JsonParameterInfo<T> : JsonParameterInfo
	{
		[CompilerGenerated]
		private readonly JsonPropertyInfo<T> _003CMatchingProperty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly T _003CDefaultValue_003Ek__BackingField;

		public new JsonConverter<T> EffectiveConverter
		{
			get
			{
				return null;
			}
		}

		public new JsonPropertyInfo<T> MatchingProperty
		{
			[CompilerGenerated]
			get
			{
				return _003CMatchingProperty_003Ek__BackingField;
			}
		}

		public new T DefaultValue
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultValue_003Ek__BackingField;
			}
		}

		public JsonParameterInfo(JsonParameterInfoValues parameterInfoValues, JsonPropertyInfo<T> matchingPropertyInfo)
			: base(null, null)
		{
		}
	}
}
