using System.Resources;

namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys;

	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => null;

	internal static string ArrayDepthTooLarge => null;

	internal static string CallFlushToAvoidDataLoss => null;

	internal static string CannotReadIncompleteUTF16 => null;

	internal static string CannotReadInvalidUTF16 => null;

	internal static string CannotStartObjectArrayAfterPrimitiveOrClose => null;

	internal static string CannotStartObjectArrayWithoutProperty => null;

	internal static string CannotTranscodeInvalidUtf8 => null;

	internal static string CannotDecodeInvalidBase64 => null;

	internal static string CannotTranscodeInvalidUtf16 => null;

	internal static string CannotEncodeInvalidUTF16 => null;

	internal static string CannotEncodeInvalidUTF8 => null;

	internal static string CannotWritePropertyWithinArray => null;

	internal static string CannotWritePropertyAfterProperty => null;

	internal static string CannotWriteValueAfterPrimitiveOrClose => null;

	internal static string CannotWriteValueWithinObject => null;

	internal static string DepthTooLarge => null;

	internal static string DestinationTooShort => null;

	internal static string EmptyJsonIsInvalid => null;

	internal static string EndOfCommentNotFound => null;

	internal static string EndOfStringNotFound => null;

	internal static string ExpectedEndAfterSingleJson => null;

	internal static string ExpectedEndOfDigitNotFound => null;

	internal static string ExpectedFalse => null;

	internal static string ExpectedJsonTokens => null;

	internal static string ExpectedOneCompleteToken => null;

	internal static string ExpectedNextDigitEValueNotFound => null;

	internal static string ExpectedNull => null;

	internal static string ExpectedSeparatorAfterPropertyNameNotFound => null;

	internal static string ExpectedStartOfPropertyNotFound => null;

	internal static string ExpectedStartOfPropertyOrValueNotFound => null;

	internal static string ExpectedStartOfValueNotFound => null;

	internal static string ExpectedTrue => null;

	internal static string ExpectedValueAfterPropertyNameNotFound => null;

	internal static string FailedToGetLargerSpan => null;

	internal static string FoundInvalidCharacter => null;

	internal static string InvalidCast => null;

	internal static string InvalidCharacterAfterEscapeWithinString => null;

	internal static string InvalidCharacterWithinString => null;

	internal static string InvalidEnumTypeWithSpecialChar => null;

	internal static string InvalidEndOfJsonNonPrimitive => null;

	internal static string InvalidHexCharacterWithinString => null;

	internal static string JsonDocumentDoesNotSupportComments => null;

	internal static string JsonElementHasWrongType => null;

	internal static string DefaultTypeInfoResolverImmutable => null;

	internal static string TypeInfoResolverChainImmutable => null;

	internal static string TypeInfoImmutable => null;

	internal static string MaxDepthMustBePositive => null;

	internal static string CommentHandlingMustBeValid => null;

	internal static string MismatchedObjectArray => null;

	internal static string CannotWriteEndAfterProperty => null;

	internal static string ObjectDepthTooLarge => null;

	internal static string PropertyNameTooLarge => null;

	internal static string FormatDecimal => null;

	internal static string FormatDouble => null;

	internal static string FormatInt32 => null;

	internal static string FormatInt64 => null;

	internal static string FormatSingle => null;

	internal static string FormatUInt32 => null;

	internal static string FormatUInt64 => null;

	internal static string RequiredDigitNotFoundAfterDecimal => null;

	internal static string RequiredDigitNotFoundAfterSign => null;

	internal static string RequiredDigitNotFoundEndOfData => null;

	internal static string SpecialNumberValuesNotSupported => null;

	internal static string ValueTooLarge => null;

	internal static string ZeroDepthAtEnd => null;

	internal static string DeserializeUnableToConvertValue => null;

	internal static string DeserializeWrongType => null;

	internal static string SerializationInvalidBufferSize => null;

	internal static string BufferWriterAdvancedTooFar => null;

	internal static string InvalidComparison => null;

	internal static string UnsupportedFormat => null;

	internal static string ExpectedStartOfPropertyOrValueAfterComment => null;

	internal static string TrailingCommaNotAllowedBeforeArrayEnd => null;

	internal static string TrailingCommaNotAllowedBeforeObjectEnd => null;

	internal static string SerializerOptionsReadOnly => null;

	internal static string SerializerOptions_InvalidChainedResolver => null;

	internal static string StreamNotWritable => null;

	internal static string CannotWriteCommentWithEmbeddedDelimiter => null;

	internal static string SerializerPropertyNameConflict => null;

	internal static string SerializerPropertyNameNull => null;

	internal static string SerializationDataExtensionPropertyInvalid => null;

	internal static string SerializationDuplicateTypeAttribute => null;

	internal static string ExtensionDataConflictsWithUnmappedMemberHandling => null;

	internal static string SerializationNotSupportedType => null;

	internal static string TypeRequiresAsyncSerialization => null;

	internal static string InvalidCharacterAtStartOfComment => null;

	internal static string UnexpectedEndOfDataWhileReadingComment => null;

	internal static string CannotSkip => null;

	internal static string NotEnoughData => null;

	internal static string UnexpectedEndOfLineSeparator => null;

	internal static string JsonSerializerDoesNotSupportComments => null;

	internal static string DeserializeNoConstructor => null;

	internal static string DeserializePolymorphicInterface => null;

	internal static string SerializationConverterOnAttributeNotCompatible => null;

	internal static string SerializationConverterOnAttributeInvalid => null;

	internal static string SerializationConverterRead => null;

	internal static string SerializationConverterNotCompatible => null;

	internal static string ResolverTypeNotCompatible => null;

	internal static string ResolverTypeInfoOptionsNotCompatible => null;

	internal static string SerializationConverterWrite => null;

	internal static string NamingPolicyReturnNull => null;

	internal static string SerializationDuplicateAttribute => null;

	internal static string SerializeUnableToSerialize => null;

	internal static string FormatByte => null;

	internal static string FormatInt16 => null;

	internal static string FormatSByte => null;

	internal static string FormatUInt16 => null;

	internal static string SerializerCycleDetected => null;

	internal static string InvalidLeadingZeroInNumber => null;

	internal static string MetadataCannotParsePreservedObjectToImmutable => null;

	internal static string MetadataDuplicateIdFound => null;

	internal static string MetadataIdIsNotFirstProperty => null;

	internal static string MetadataInvalidReferenceToValueType => null;

	internal static string MetadataInvalidTokenAfterValues => null;

	internal static string MetadataPreservedArrayFailed => null;

	internal static string MetadataInvalidPropertyInArrayMetadata => null;

	internal static string MetadataStandaloneValuesProperty => null;

	internal static string MetadataReferenceCannotContainOtherProperties => null;

	internal static string MetadataReferenceNotFound => null;

	internal static string MetadataValueWasNotString => null;

	internal static string MetadataInvalidPropertyWithLeadingDollarSign => null;

	internal static string MetadataUnexpectedProperty => null;

	internal static string UnmappedJsonProperty => null;

	internal static string MetadataDuplicateTypeProperty => null;

	internal static string MultipleMembersBindWithConstructorParameter => null;

	internal static string ConstructorParamIncompleteBinding => null;

	internal static string ObjectWithParameterizedCtorRefMetadataNotSupported => null;

	internal static string SerializerConverterFactoryReturnsNull => null;

	internal static string SerializationNotSupportedParentType => null;

	internal static string ExtensionDataCannotBindToCtorParam => null;

	internal static string BufferMaximumSizeExceeded => null;

	internal static string CannotSerializeInvalidType => null;

	internal static string SerializeTypeInstanceNotSupported => null;

	internal static string JsonIncludeOnInaccessibleProperty => null;

	internal static string CannotSerializeInvalidMember => null;

	internal static string CannotPopulateCollection => null;

	internal static string ConstructorContainsNullParameterNames => null;

	internal static string DefaultIgnoreConditionAlreadySpecified => null;

	internal static string DefaultIgnoreConditionInvalid => null;

	internal static string DictionaryKeyTypeNotSupported => null;

	internal static string IgnoreConditionOnValueTypeInvalid => null;

	internal static string NumberHandlingOnPropertyInvalid => null;

	internal static string ConverterCanConvertMultipleTypes => null;

	internal static string MetadataReferenceOfTypeCannotBeAssignedToType => null;

	internal static string DeserializeUnableToAssignValue => null;

	internal static string DeserializeUnableToAssignNull => null;

	internal static string SerializerConverterFactoryReturnsJsonConverterFactory => null;

	internal static string SerializerConverterFactoryInvalidArgument => null;

	internal static string NodeElementWrongType => null;

	internal static string NodeElementCannotBeObjectOrArray => null;

	internal static string NodeAlreadyHasParent => null;

	internal static string NodeCycleDetected => null;

	internal static string NodeUnableToConvert => null;

	internal static string NodeUnableToConvertElement => null;

	internal static string NodeValueNotAllowed => null;

	internal static string NodeWrongType => null;

	internal static string NodeParentWrongType => null;

	internal static string NodeDuplicateKey => null;

	internal static string SerializerContextOptionsReadOnly => null;

	internal static string ConverterForPropertyMustBeValid => null;

	internal static string NoMetadataForType => null;

	internal static string AmbiguousMetadataForType => null;

	internal static string CollectionIsReadOnly => null;

	internal static string ArrayIndexNegative => null;

	internal static string ArrayTooSmall => null;

	internal static string NodeJsonObjectCustomConverterNotAllowedOnExtensionProperty => null;

	internal static string NoMetadataForTypeProperties => null;

	internal static string FieldCannotBeVirtual => null;

	internal static string MissingFSharpCoreMember => null;

	internal static string FSharpDiscriminatedUnionsNotSupported => null;

	internal static string Polymorphism_BaseConverterDoesNotSupportMetadata => null;

	internal static string Polymorphism_DerivedConverterDoesNotSupportMetadata => null;

	internal static string Polymorphism_TypeDoesNotSupportPolymorphism => null;

	internal static string Polymorphism_DerivedTypeIsNotSupported => null;

	internal static string Polymorphism_DerivedTypeIsAlreadySpecified => null;

	internal static string Polymorphism_TypeDicriminatorIdIsAlreadySpecified => null;

	internal static string Polymorphism_InvalidCustomTypeDiscriminatorPropertyName => null;

	internal static string Polymorphism_ConfigurationDoesNotSpecifyDerivedTypes => null;

	internal static string Polymorphism_UnrecognizedTypeDiscriminator => null;

	internal static string Polymorphism_RuntimeTypeNotSupported => null;

	internal static string Polymorphism_RuntimeTypeDiamondAmbiguity => null;

	internal static string InvalidJsonTypeInfoOperationForKind => null;

	internal static string CreateObjectConverterNotCompatible => null;

	internal static string JsonPropertyInfoBoundToDifferentParent => null;

	internal static string JsonSerializerOptionsNoTypeInfoResolverSpecified => null;

	internal static string JsonSerializerIsReflectionDisabled => null;

	internal static string JsonPolymorphismOptionsAssociatedWithDifferentJsonTypeInfo => null;

	internal static string JsonPropertyRequiredAndNotDeserializable => null;

	internal static string JsonPropertyRequiredAndExtensionData => null;

	internal static string JsonRequiredPropertiesMissing => null;

	internal static string ObjectCreationHandlingPopulateNotSupportedByConverter => null;

	internal static string ObjectCreationHandlingPropertyMustHaveAGetter => null;

	internal static string ObjectCreationHandlingPropertyValueTypeMustHaveASetter => null;

	internal static string ObjectCreationHandlingPropertyCannotAllowPolymorphicDeserialization => null;

	internal static string ObjectCreationHandlingPropertyCannotAllowReadOnlyMember => null;

	internal static string ObjectCreationHandlingPropertyCannotAllowReferenceHandling => null;

	internal static string ObjectCreationHandlingPropertyDoesNotSupportParameterizedConstructors => null;

	internal static string FormatInt128 => null;

	internal static string FormatUInt128 => null;

	internal static string FormatHalf => null;

	internal static bool UsingResourceKeys()
	{
		return false;
	}

	private static string GetResourceString(string resourceKey)
	{
		return null;
	}

	private static string GetResourceString(string resourceKey, string defaultString)
	{
		return null;
	}

	internal static string Format(string resourceFormat, object p1)
	{
		return null;
	}

	internal static string Format(string resourceFormat, object p1, object p2)
	{
		return null;
	}

	internal static string Format(string resourceFormat, object p1, object p2, object p3)
	{
		return null;
	}

	internal static string Format(string resourceFormat, params object[] args)
	{
		return null;
	}

	internal static string Format(IFormatProvider provider, string resourceFormat, object p1)
	{
		return null;
	}

	internal static string Format(IFormatProvider provider, string resourceFormat, object p1, object p2)
	{
		return null;
	}

	internal static string Format(IFormatProvider provider, string resourceFormat, object p1, object p2, object p3)
	{
		return null;
	}

	internal static string Format(IFormatProvider provider, string resourceFormat, params object[] args)
	{
		return null;
	}
}
