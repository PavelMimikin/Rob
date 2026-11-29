using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Serialization.Metadata;

internal sealed class PolymorphicTypeResolver
{
	private sealed class DerivedJsonTypeInfo
	{
		public object TypeDiscriminator { get; }

		public JsonTypeInfo JsonTypeInfo { get; }

		public DerivedJsonTypeInfo(object typeDiscriminator, JsonTypeInfo derivedTypeInfo)
		{
		}
	}

	private readonly ConcurrentDictionary<Type, DerivedJsonTypeInfo> _typeToDiscriminatorId;

	private readonly Dictionary<object, DerivedJsonTypeInfo> _discriminatorIdtoType;

	private readonly JsonSerializerOptions _options;

	public Type BaseType { get; }

	public JsonUnknownDerivedTypeHandling UnknownDerivedTypeHandling { get; }

	public bool UsesTypeDiscriminators { get; }

	public bool IgnoreUnrecognizedTypeDiscriminators { get; }

	public byte[] CustomTypeDiscriminatorPropertyNameUtf8 { get; }

	public JsonEncodedText? CustomTypeDiscriminatorPropertyNameJsonEncoded { get; }

	public PolymorphicTypeResolver(JsonSerializerOptions options, JsonPolymorphismOptions polymorphismOptions, Type baseType, bool converterCanHaveMetadata)
	{
	}

	public bool TryGetDerivedJsonTypeInfo(Type runtimeType, [NotNullWhen(true)] out JsonTypeInfo jsonTypeInfo, out object typeDiscriminator)
	{
		jsonTypeInfo = null;
		typeDiscriminator = null;
		return false;
	}

	public bool TryGetDerivedJsonTypeInfo(object typeDiscriminator, [NotNullWhen(true)] out JsonTypeInfo jsonTypeInfo)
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
