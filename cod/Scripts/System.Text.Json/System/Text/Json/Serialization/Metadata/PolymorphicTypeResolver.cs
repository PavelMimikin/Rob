using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	internal sealed class PolymorphicTypeResolver
	{
		private sealed class DerivedJsonTypeInfo
		{
			[CompilerGenerated]
			private readonly object _003CTypeDiscriminator_003Ek__BackingField;

			[CompilerGenerated]
			private readonly JsonTypeInfo _003CJsonTypeInfo_003Ek__BackingField;

			public object TypeDiscriminator
			{
				[CompilerGenerated]
				get
				{
					return _003CTypeDiscriminator_003Ek__BackingField;
				}
			}

			public JsonTypeInfo JsonTypeInfo
			{
				[CompilerGenerated]
				get
				{
					return _003CJsonTypeInfo_003Ek__BackingField;
				}
			}

			public DerivedJsonTypeInfo(object typeDiscriminator, JsonTypeInfo derivedTypeInfo)
			{
			}
		}

		private readonly ConcurrentDictionary<Type, DerivedJsonTypeInfo> _typeToDiscriminatorId;

		private readonly Dictionary<object, DerivedJsonTypeInfo> _discriminatorIdtoType;

		private readonly JsonSerializerOptions _options;

		[CompilerGenerated]
		private readonly Type _003CBaseType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly JsonUnknownDerivedTypeHandling _003CUnknownDerivedTypeHandling_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CUsesTypeDiscriminators_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIgnoreUnrecognizedTypeDiscriminators_003Ek__BackingField;

		[CompilerGenerated]
		private readonly byte[] _003CCustomTypeDiscriminatorPropertyNameUtf8_003Ek__BackingField;

		[CompilerGenerated]
		private readonly JsonEncodedText? _003CCustomTypeDiscriminatorPropertyNameJsonEncoded_003Ek__BackingField;

		public Type BaseType
		{
			[CompilerGenerated]
			get
			{
				return _003CBaseType_003Ek__BackingField;
			}
		}

		public JsonUnknownDerivedTypeHandling UnknownDerivedTypeHandling
		{
			[CompilerGenerated]
			get
			{
				return _003CUnknownDerivedTypeHandling_003Ek__BackingField;
			}
		}

		public bool UsesTypeDiscriminators
		{
			[CompilerGenerated]
			get
			{
				return _003CUsesTypeDiscriminators_003Ek__BackingField;
			}
		}

		public bool IgnoreUnrecognizedTypeDiscriminators
		{
			[CompilerGenerated]
			get
			{
				return _003CIgnoreUnrecognizedTypeDiscriminators_003Ek__BackingField;
			}
		}

		public byte[] CustomTypeDiscriminatorPropertyNameUtf8
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomTypeDiscriminatorPropertyNameUtf8_003Ek__BackingField;
			}
		}

		public JsonEncodedText? CustomTypeDiscriminatorPropertyNameJsonEncoded
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomTypeDiscriminatorPropertyNameJsonEncoded_003Ek__BackingField;
			}
		}

		public PolymorphicTypeResolver(JsonSerializerOptions options, JsonPolymorphismOptions polymorphismOptions, Type baseType, bool converterCanHaveMetadata)
		{
		}

		public bool TryGetDerivedJsonTypeInfo(Type runtimeType, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out JsonTypeInfo jsonTypeInfo, out object typeDiscriminator)
		{
			jsonTypeInfo = null;
			typeDiscriminator = null;
			return false;
		}

		public bool TryGetDerivedJsonTypeInfo(object typeDiscriminator, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out JsonTypeInfo jsonTypeInfo)
		{
			jsonTypeInfo = null;
			return false;
		}

		public static bool IsSupportedPolymorphicBaseType(Type type)
		{
			return false;
		}

		public static bool IsSupportedDerivedType(Type baseType, Type derivedType)
		{
			return false;
		}

		[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2070:UnrecognizedReflectionPattern", Justification = "The call to GetInterfaces will cross-reference results with interface types already declared as derived types of the polymorphic base type.")]
		private DerivedJsonTypeInfo CalculateNearestAncestor(Type type)
		{
			return null;
		}

		[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2075:UnrecognizedReflectionPattern", Justification = "The call to GetInterfaces will cross-reference results with interface types already declared as derived types of the polymorphic base type.")]
		internal static JsonTypeInfo FindNearestPolymorphicBaseType(JsonTypeInfo typeInfo)
		{
			return null;
		}
	}
}
