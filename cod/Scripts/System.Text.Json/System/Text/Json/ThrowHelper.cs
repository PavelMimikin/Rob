using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json
{
	internal static class ThrowHelper
	{
		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowArgumentNullException(string parameterName)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowArgumentOutOfRangeException_NewLine(string parameterName)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowArgumentOutOfRangeException_IndentCharacter(string parameterName)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowArgumentOutOfRangeException_IndentSize(string parameterName, int minimumSize, int maximumSize)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowArgumentOutOfRangeException_MaxDepthMustBePositive(string parameterName)
		{
		}

		private static ArgumentOutOfRangeException GetArgumentOutOfRangeException(string parameterName, string message)
		{
			return null;
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowArgumentOutOfRangeException_CommentEnumMustBeInRange(string parameterName)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowArgumentOutOfRangeException_JsonConverterFactory_TypeNotSupported(Type typeToConvert)
		{
		}

		private static ArgumentException GetArgumentException(string message)
		{
			return null;
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowArgumentException(string message)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowArgumentException_DestinationTooShort()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowArgumentException_PropertyNameTooLarge(int tokenLength)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowArgumentException_ValueTooLarge(long tokenLength)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowArgumentException_ValueNotSupported()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_NeedLargerSpan()
		{
		}

		private static InvalidOperationException GetInvalidOperationException(string message)
		{
			return null;
		}

		public static InvalidOperationException GetInvalidOperationException_ExpectedArray(JsonTokenType tokenType)
		{
			return null;
		}

		public static InvalidOperationException GetInvalidOperationException_ExpectedObject(JsonTokenType tokenType)
		{
			return null;
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ExpectedNumber(JsonTokenType tokenType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ExpectedBoolean(JsonTokenType tokenType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ExpectedString(JsonTokenType tokenType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ExpectedPropertyName(JsonTokenType tokenType)
		{
		}

		private static InvalidOperationException GetInvalidOperationException(string message, JsonTokenType tokenType)
		{
			return null;
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		internal static void ThrowJsonElementWrongTypeException(JsonTokenType expectedType, JsonTokenType actualType)
		{
		}

		internal static InvalidOperationException GetJsonElementWrongTypeException(JsonValueKind expectedType, JsonValueKind actualType)
		{
			return null;
		}

		internal static InvalidOperationException GetJsonElementWrongTypeException(string expectedTypeName, JsonValueKind actualType)
		{
			return null;
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonReaderException(ref Utf8JsonReader json, ExceptionResource resource, byte nextByte = 0, ReadOnlySpan<byte> bytes = default(ReadOnlySpan<byte>))
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public static JsonException GetJsonReaderException(ref Utf8JsonReader json, ExceptionResource resource, byte nextByte, ReadOnlySpan<byte> bytes)
		{
			return null;
		}

		private static bool IsPrintable(byte value)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static string GetPrintableString(byte value)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private static string GetResourceString(ref Utf8JsonReader json, ExceptionResource resource, byte nextByte, string characters)
		{
			return null;
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException(ExceptionResource resource, int currentDepth, int maxDepth, byte token, JsonTokenType tokenType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowArgumentException_InvalidUTF8(ReadOnlySpan<byte> value)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowArgumentException_InvalidUTF16(int charAsInt)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ReadInvalidUTF16(int charAsInt)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ReadIncompleteUTF16()
		{
		}

		public static InvalidOperationException GetInvalidOperationException_ReadInvalidUTF8(DecoderFallbackException innerException = null)
		{
			return null;
		}

		public static ArgumentException GetArgumentException_ReadInvalidUTF16(EncoderFallbackException innerException)
		{
			return null;
		}

		public static InvalidOperationException GetInvalidOperationException(string message, Exception innerException)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public static InvalidOperationException GetInvalidOperationException(ExceptionResource resource, int currentDepth, int maxDepth, byte token, JsonTokenType tokenType)
		{
			return null;
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowOutOfMemoryException(uint capacity)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private static string GetResourceString(ExceptionResource resource, int currentDepth, int maxDepth, byte token, JsonTokenType tokenType)
		{
			return null;
		}

		public static void ThrowFormatException(NumericType numericType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowFormatException(DataType dataType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ExpectedChar(JsonTokenType tokenType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowObjectDisposedException_Utf8JsonWriter()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowObjectDisposedException_JsonDocument()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_NodeAlreadyHasParent()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_NodeCycleDetected()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_NodeElementCannotBeObjectOrArray()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_NodeWrongType([ParamCollection][ScopedRef] ReadOnlySpan<string> supportedTypeNames)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_NodeUnableToConvert(Type sourceType, Type destinationType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_NodeUnableToConvertElement(JsonValueKind valueKind, Type destinationType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowNotSupportedException_SerializationNotSupported(Type propertyType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowNotSupportedException_TypeRequiresAsyncSerialization(Type propertyType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowNotSupportedException_DictionaryKeyTypeNotSupported(Type keyType, JsonConverter converter)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_DeserializeUnableToConvertValue(Type propertyType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidCastException_DeserializeUnableToAssignValue(Type typeOfValue, Type declaredType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_DeserializeUnableToAssignNull(Type declaredType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_PropertyGetterDisallowNull(string propertyName, Type declaringType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_PropertySetterDisallowNull(string propertyName, Type declaringType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_ConstructorParameterDisallowNull(string parameterName, Type declaringType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ObjectCreationHandlingPopulateNotSupportedByConverter(JsonPropertyInfo propertyInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ObjectCreationHandlingPropertyMustHaveAGetter(JsonPropertyInfo propertyInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ObjectCreationHandlingPropertyValueTypeMustHaveASetter(JsonPropertyInfo propertyInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ObjectCreationHandlingPropertyCannotAllowPolymorphicDeserialization(JsonPropertyInfo propertyInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ObjectCreationHandlingPropertyCannotAllowReadOnlyMember(JsonPropertyInfo propertyInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ObjectCreationHandlingPropertyCannotAllowReferenceHandling()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowNotSupportedException_ObjectCreationHandlingPropertyDoesNotSupportParameterizedConstructors()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_SerializationConverterRead(JsonConverter converter)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_SerializationConverterWrite(JsonConverter converter)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_SerializerCycleDetected(int maxDepth)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException(string message = null)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowArgumentException_CannotSerializeInvalidType(string paramName, Type typeToConvert, Type declaringType, string propertyName)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_CannotSerializeInvalidType(Type typeToConvert, Type declaringType, MemberInfo memberInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_SerializationConverterNotCompatible(Type converterType, Type type)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ResolverTypeNotCompatible(Type requestedType, Type actualType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ResolverTypeInfoOptionsNotCompatible()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_JsonSerializerOptionsNoTypeInfoResolverSpecified()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_JsonSerializerIsReflectionDisabled()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_SerializationConverterOnAttributeInvalid(Type classType, MemberInfo memberInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_SerializationConverterOnAttributeNotCompatible(Type classTypeAttributeIsOn, MemberInfo memberInfo, Type typeToConvert)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_SerializerOptionsReadOnly(JsonSerializerContext context)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_DefaultTypeInfoResolverImmutable()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_TypeInfoResolverChainImmutable()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_TypeInfoImmutable()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_SerializerPropertyNameConflict(Type type, string propertyName)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_SerializerPropertyNameNull(JsonPropertyInfo jsonPropertyInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_JsonPropertyRequiredAndNotDeserializable(JsonPropertyInfo jsonPropertyInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_JsonPropertyRequiredAndExtensionData(JsonPropertyInfo jsonPropertyInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_JsonRequiredPropertyMissing(JsonTypeInfo parent, BitArray assignedOrNotRequiredPropertiesSet)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_DuplicatePropertyNotAllowed(JsonPropertyInfo property)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_DuplicatePropertyNotAllowed()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_DuplicatePropertyNotAllowed(string name)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_DuplicatePropertyNotAllowed(ReadOnlySpan<byte> nameBytes)
		{
		}

		private static string Truncate(ReadOnlySpan<char> str)
		{
			return null;
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_NamingPolicyReturnNull(JsonNamingPolicy namingPolicy)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_SerializerConverterFactoryReturnsNull(Type converterType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_SerializerConverterFactoryReturnsJsonConverterFactorty(Type converterType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_MultiplePropertiesBindToConstructorParameters(Type parentType, string parameterName, string firstMatchName, string secondMatchName)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ConstructorParameterIncompleteBinding(Type parentType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ExtensionDataCannotBindToCtorParam(string propertyName, JsonPropertyInfo jsonPropertyInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_JsonIncludeOnInaccessibleProperty(string memberName, Type declaringType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_IgnoreConditionOnValueTypeInvalid(string clrPropertyName, Type propertyDeclaringType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_NumberHandlingOnPropertyInvalid(JsonPropertyInfo jsonPropertyInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ConverterCanConvertMultipleTypes(Type runtimePropertyType, JsonConverter jsonConverter)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowNotSupportedException_ObjectWithParameterizedCtorRefMetadataNotSupported(ReadOnlySpan<byte> propertyName, ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_JsonTypeInfoOperationNotPossibleForKind(JsonTypeInfoKind kind)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_JsonTypeInfoOnDeserializingCallbacksNotSupported(Type type)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_CreateObjectConverterNotCompatible(Type type)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ReThrowWithPath([ScopedRef] ref ReadStack state, JsonReaderException ex)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ReThrowWithPath([ScopedRef] ref ReadStack state, [In][IsReadOnly] ref Utf8JsonReader reader, Exception ex)
		{
		}

		public static void AddJsonExceptionInformation([ScopedRef] ref ReadStack state, [In][IsReadOnly] ref Utf8JsonReader reader, JsonException ex)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ReThrowWithPath(ref WriteStack state, Exception ex)
		{
		}

		public static void AddJsonExceptionInformation(ref WriteStack state, JsonException ex)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_SerializationDuplicateAttribute(Type attribute, MemberInfo memberInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_SerializationDuplicateTypeAttribute(Type classType, Type attribute)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_SerializationDuplicateTypeAttribute<TAttribute>(Type classType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_ExtensionDataConflictsWithUnmappedMemberHandling(Type classType, JsonPropertyInfo jsonPropertyInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_SerializationDataExtensionPropertyInvalid(JsonPropertyInfo jsonPropertyInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_PropertyTypeNotNullable(JsonPropertyInfo jsonPropertyInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_NodeJsonObjectCustomConverterNotAllowedOnExtensionProperty()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowNotSupportedException([ScopedRef] ref ReadStack state, [In][IsReadOnly] ref Utf8JsonReader reader, Exception innerException)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowNotSupportedException(ref WriteStack state, Exception innerException)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowNotSupportedException_DeserializeNoConstructor(JsonTypeInfo typeInfo, ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowNotSupportedException_CannotPopulateCollection(Type type, ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_MetadataValuesInvalidToken(JsonTokenType tokenType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_MetadataReferenceNotFound(string id)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_MetadataValueWasNotString(JsonTokenType tokenType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_MetadataValueWasNotString(JsonValueKind valueKind)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_MetadataReferenceObjectCannotContainOtherProperties(ReadOnlySpan<byte> propertyName, [ScopedRef] ref ReadStack state)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_MetadataUnexpectedProperty(ReadOnlySpan<byte> propertyName, [ScopedRef] ref ReadStack state)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_UnmappedJsonProperty(Type type, string unmappedPropertyName)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_MetadataReferenceObjectCannotContainOtherProperties()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_MetadataIdCannotBeCombinedWithRef(ReadOnlySpan<byte> propertyName, [ScopedRef] ref ReadStack state)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_MetadataStandaloneValuesProperty([ScopedRef] ref ReadStack state, ReadOnlySpan<byte> propertyName)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_MetadataInvalidPropertyWithLeadingDollarSign(ReadOnlySpan<byte> propertyName, [ScopedRef] ref ReadStack state, [In][IsReadOnly] ref Utf8JsonReader reader)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_MetadataDuplicateIdFound(string id)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_DuplicateMetadataProperty(ReadOnlySpan<byte> utf8PropertyName)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_MetadataInvalidReferenceToValueType(Type propertyType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_MetadataInvalidPropertyInArrayMetadata([ScopedRef] ref ReadStack state, Type propertyType, [In][IsReadOnly] ref Utf8JsonReader reader)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_MetadataPreservedArrayValuesNotFound([ScopedRef] ref ReadStack state, Type propertyType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_MetadataCannotParsePreservedObjectIntoImmutable(Type propertyType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_MetadataReferenceOfTypeCannotBeAssignedToType(string referenceId, Type currentType, Type typeToConvert)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_JsonPropertyInfoIsBoundToDifferentJsonTypeInfo(JsonPropertyInfo propertyInfo)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		internal static void ThrowUnexpectedMetadataException(ReadOnlySpan<byte> propertyName, ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowNotSupportedException_NoMetadataForType(Type type, IJsonTypeInfoResolver resolver)
		{
		}

		public static NotSupportedException GetNotSupportedException_AmbiguousMetadataForType(Type type, Type match1, Type match2)
		{
			return null;
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowNotSupportedException_ConstructorContainsNullParameterNames(Type declaringType)
		{
		}

		public static Exception GetInvalidOperationException_NoMetadataForTypeProperties(IJsonTypeInfoResolver resolver, Type type)
		{
			return null;
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_NoMetadataForTypeProperties(IJsonTypeInfoResolver resolver, Type type)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowMissingMemberException_MissingFSharpCoreMember(string missingFsharpCoreMember)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowNotSupportedException_BaseConverterDoesNotSupportMetadata(Type derivedType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowNotSupportedException_DerivedConverterDoesNotSupportMetadata(Type derivedType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowNotSupportedException_RuntimeTypeNotSupported(Type baseType, Type runtimeType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowNotSupportedException_RuntimeTypeDiamondAmbiguity(Type baseType, Type runtimeType, Type derivedType1, Type derivedType2)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_TypeDoesNotSupportPolymorphism(Type baseType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_DerivedTypeNotSupported(Type baseType, Type derivedType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_DerivedTypeIsAlreadySpecified(Type baseType, Type derivedType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_TypeDicriminatorIdIsAlreadySpecified(Type baseType, object typeDiscriminator)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_InvalidCustomTypeDiscriminatorPropertyName()
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_PropertyConflictsWithMetadataPropertyName(Type type, string propertyName)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_PolymorphicTypeConfigurationDoesNotSpecifyDerivedTypes(Type baseType)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowInvalidOperationException_UnsupportedEnumIdentifier(Type enumType, string enumName)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		public static void ThrowJsonException_UnrecognizedTypeDiscriminator(object typeDiscriminator)
		{
		}
	}
}
