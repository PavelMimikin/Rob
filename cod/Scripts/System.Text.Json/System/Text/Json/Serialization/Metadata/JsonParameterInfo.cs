using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class JsonParameterInfo
	{
		[CompilerGenerated]
		private readonly int _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasDefaultValue_003Ek__BackingField;

		private readonly object DefaultValue;

		[CompilerGenerated]
		private readonly bool _003CIsMemberInitializer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly JsonPropertyInfo _003CMatchingProperty_003Ek__BackingField;

		public int Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Type ParameterType
		{
			get
			{
				return null;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public bool HasDefaultValue
		{
			[CompilerGenerated]
			get
			{
				return _003CHasDefaultValue_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		internal object EffectiveDefaultValue { get; protected set; }

		public bool IsNullable
		{
			get
			{
				return false;
			}
		}

		public bool IsMemberInitializer
		{
			[CompilerGenerated]
			get
			{
				return _003CIsMemberInitializer_003Ek__BackingField;
			}
		}

		internal JsonPropertyInfo MatchingProperty
		{
			[CompilerGenerated]
			get
			{
				return _003CMatchingProperty_003Ek__BackingField;
			}
		}

		internal JsonConverter EffectiveConverter
		{
			get
			{
				return null;
			}
		}

		internal bool IgnoreNullTokensOnRead
		{
			get
			{
				return false;
			}
		}

		internal JsonSerializerOptions Options
		{
			get
			{
				return null;
			}
		}

		internal byte[] JsonNameAsUtf8Bytes
		{
			get
			{
				return null;
			}
		}

		internal JsonNumberHandling? NumberHandling
		{
			get
			{
				return null;
			}
		}

		internal JsonTypeInfo JsonTypeInfo
		{
			get
			{
				return null;
			}
		}

		internal bool ShouldDeserialize
		{
			get
			{
				return false;
			}
		}

		internal bool IsRequiredParameter
		{
			get
			{
				return false;
			}
		}

		internal JsonParameterInfo(JsonParameterInfoValues parameterInfoValues, JsonPropertyInfo matchingProperty)
		{
		}
	}
	internal sealed class JsonParameterInfo<T> : JsonParameterInfo
	{
		[CompilerGenerated]
		private readonly JsonPropertyInfo<T> _003CMatchingProperty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly T _003CEffectiveDefaultValue_003Ek__BackingField;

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

		public new T EffectiveDefaultValue
		{
			[CompilerGenerated]
			get
			{
				return _003CEffectiveDefaultValue_003Ek__BackingField;
			}
		}

		public JsonParameterInfo(JsonParameterInfoValues parameterInfoValues, JsonPropertyInfo<T> matchingPropertyInfo)
			: base(null, null)
		{
		}
	}
}
