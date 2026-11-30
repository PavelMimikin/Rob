using System.Resources;

namespace System
{
	internal static class SR
	{
		private static readonly bool s_usingResourceKeys;

		private static ResourceManager s_resourceManager;

		internal static ResourceManager ResourceManager
		{
			get
			{
				return null;
			}
		}

		internal static string ArrayDepthTooLarge
		{
			get
			{
				return null;
			}
		}

		internal static string CallFlushToAvoidDataLoss
		{
			get
			{
				return null;
			}
		}

		internal static string CannotReadIncompleteUTF16
		{
			get
			{
				return null;
			}
		}

		internal static string CannotReadInvalidUTF16
		{
			get
			{
				return null;
			}
		}

		internal static string CannotStartObjectArrayAfterPrimitiveOrClose
		{
			get
			{
				return null;
			}
		}

		internal static string CannotStartObjectArrayWithoutProperty
		{
			get
			{
				return null;
			}
		}

		internal static string CannotTranscodeInvalidUtf8
		{
			get
			{
				return null;
			}
		}

		internal static string CannotDecodeInvalidBase64
		{
			get
			{
				return null;
			}
		}

		internal static string CannotTranscodeInvalidUtf16
		{
			get
			{
				return null;
			}
		}

		internal static string CannotEncodeInvalidUTF16
		{
			get
			{
				return null;
			}
		}

		internal static string CannotEncodeInvalidUTF8
		{
			get
			{
				return null;
			}
		}

		internal static string CannotWritePropertyWithinArray
		{
			get
			{
				return null;
			}
		}

		internal static string CannotWritePropertyAfterProperty
		{
			get
			{
				return null;
			}
		}

		internal static string CannotWriteValueAfterPrimitiveOrClose
		{
			get
			{
				return null;
			}
		}

		internal static string CannotWriteValueWithinObject
		{
			get
			{
				return null;
			}
		}

		internal static string DepthTooLarge
		{
			get
			{
				return null;
			}
		}

		internal static string DestinationTooShort
		{
			get
			{
				return null;
			}
		}

		internal static string EmptyJsonIsInvalid
		{
			get
			{
				return null;
			}
		}

		internal static string EndOfCommentNotFound
		{
			get
			{
				return null;
			}
		}

		internal static string EndOfStringNotFound
		{
			get
			{
				return null;
			}
		}

		internal static string ExpectedEndAfterSingleJson
		{
			get
			{
				return null;
			}
		}

		internal static string ExpectedEndOfDigitNotFound
		{
			get
			{
				return null;
			}
		}

		internal static string ExpectedFalse
		{
			get
			{
				return null;
			}
		}

		internal static string ExpectedJsonTokens
		{
			get
			{
				return null;
			}
		}

		internal static string ExpectedOneCompleteToken
		{
			get
			{
				return null;
			}
		}

		internal static string ExpectedNextDigitEValueNotFound
		{
			get
			{
				return null;
			}
		}

		internal static string ExpectedNull
		{
			get
			{
				return null;
			}
		}

		internal static string ExpectedSeparatorAfterPropertyNameNotFound
		{
			get
			{
				return null;
			}
		}

		internal static string ExpectedStartOfPropertyNotFound
		{
			get
			{
				return null;
			}
		}

		internal static string ExpectedStartOfPropertyOrValueNotFound
		{
			get
			{
				return null;
			}
		}

		internal static string ExpectedStartOfValueNotFound
		{
			get
			{
				return null;
			}
		}

		internal static string ExpectedTrue
		{
			get
			{
				return null;
			}
		}

		internal static string ExpectedValueAfterPropertyNameNotFound
		{
			get
			{
				return null;
			}
		}

		internal static string FailedToGetLargerSpan
		{
			get
			{
				return null;
			}
		}

		internal static string FoundInvalidCharacter
		{
			get
			{
				return null;
			}
		}

		internal static string InvalidCast
		{
			get
			{
				return null;
			}
		}

		internal static string InvalidCharacterAfterEscapeWithinString
		{
			get
			{
				return null;
			}
		}

		internal static string InvalidCharacterWithinString
		{
			get
			{
				return null;
			}
		}

		internal static string InvalidEnumTypeWithSpecialChar
		{
			get
			{
				return null;
			}
		}

		internal static string InvalidEndOfJsonNonPrimitive
		{
			get
			{
				return null;
			}
		}

		internal static string InvalidHexCharacterWithinString
		{
			get
			{
				return null;
			}
		}

		internal static string JsonDocumentDoesNotSupportComments
		{
			get
			{
				return null;
			}
		}

		internal static string JsonElementHasWrongType
		{
			get
			{
				return null;
			}
		}

		internal static string DefaultTypeInfoResolverImmutable
		{
			get
			{
				return null;
			}
		}

		internal static string TypeInfoResolverChainImmutable
		{
			get
			{
				return null;
			}
		}

		internal static string TypeInfoImmutable
		{
			get
			{
				return null;
			}
		}

		internal static string MaxDepthMustBePositive
		{
			get
			{
				return null;
			}
		}

		internal static string CommentHandlingMustBeValid
		{
			get
			{
				return null;
			}
		}

		internal static string MismatchedObjectArray
		{
			get
			{
				return null;
			}
		}

		internal static string CannotWriteEndAfterProperty
		{
			get
			{
				return null;
			}
		}

		internal static string ObjectDepthTooLarge
		{
			get
			{
				return null;
			}
		}

		internal static string PropertyNameTooLarge
		{
			get
			{
				return null;
			}
		}

		internal static string FormatDecimal
		{
			get
			{
				return null;
			}
		}

		internal static string FormatDouble
		{
			get
			{
				return null;
			}
		}

		internal static string FormatInt32
		{
			get
			{
				return null;
			}
		}

		internal static string FormatInt64
		{
			get
			{
				return null;
			}
		}

		internal static string FormatSingle
		{
			get
			{
				return null;
			}
		}

		internal static string FormatUInt32
		{
			get
			{
				return null;
			}
		}

		internal static string FormatUInt64
		{
			get
			{
				return null;
			}
		}

		internal static string RequiredDigitNotFoundAfterDecimal
		{
			get
			{
				return null;
			}
		}

		internal static string RequiredDigitNotFoundAfterSign
		{
			get
			{
				return null;
			}
		}

		internal static string RequiredDigitNotFoundEndOfData
		{
			get
			{
				return null;
			}
		}

		internal static string SpecialNumberValuesNotSupported
		{
			get
			{
				return null;
			}
		}

		internal static string ValueTooLarge
		{
			get
			{
				return null;
			}
		}

		internal static string ZeroDepthAtEnd
		{
			get
			{
				return null;
			}
		}

		internal static string DeserializeUnableToConvertValue
		{
			get
			{
				return null;
			}
		}

		internal static string DeserializeWrongType
		{
			get
			{
				return null;
			}
		}

		internal static string SerializationInvalidBufferSize
		{
			get
			{
				return null;
			}
		}

		internal static string BufferWriterAdvancedTooFar
		{
			get
			{
				return null;
			}
		}

		internal static string InvalidComparison
		{
			get
			{
				return null;
			}
		}

		internal static string UnsupportedFormat
		{
			get
			{
				return null;
			}
		}

		internal static string ExpectedStartOfPropertyOrValueAfterComment
		{
			get
			{
				return null;
			}
		}

		internal static string TrailingCommaNotAllowedBeforeArrayEnd
		{
			get
			{
				return null;
			}
		}

		internal static string TrailingCommaNotAllowedBeforeObjectEnd
		{
			get
			{
				return null;
			}
		}

		internal static string SerializerOptionsReadOnly
		{
			get
			{
				return null;
			}
		}

		internal static string SerializerOptions_InvalidChainedResolver
		{
			get
			{
				return null;
			}
		}

		internal static string StreamNotWritable
		{
			get
			{
				return null;
			}
		}

		internal static string CannotWriteCommentWithEmbeddedDelimiter
		{
			get
			{
				return null;
			}
		}

		internal static string SerializerPropertyNameConflict
		{
			get
			{
				return null;
			}
		}

		internal static string SerializerPropertyNameNull
		{
			get
			{
				return null;
			}
		}

		internal static string SerializationDataExtensionPropertyInvalid
		{
			get
			{
				return null;
			}
		}

		internal static string SerializationDuplicateTypeAttribute
		{
			get
			{
				return null;
			}
		}

		internal static string ExtensionDataConflictsWithUnmappedMemberHandling
		{
			get
			{
				return null;
			}
		}

		internal static string SerializationNotSupportedType
		{
			get
			{
				return null;
			}
		}

		internal static string TypeRequiresAsyncSerialization
		{
			get
			{
				return null;
			}
		}

		internal static string InvalidCharacterAtStartOfComment
		{
			get
			{
				return null;
			}
		}

		internal static string UnexpectedEndOfDataWhileReadingComment
		{
			get
			{
				return null;
			}
		}

		internal static string CannotSkip
		{
			get
			{
				return null;
			}
		}

		internal static string NotEnoughData
		{
			get
			{
				return null;
			}
		}

		internal static string UnexpectedEndOfLineSeparator
		{
			get
			{
				return null;
			}
		}

		internal static string JsonSerializerDoesNotSupportComments
		{
			get
			{
				return null;
			}
		}

		internal static string DeserializeNoConstructor
		{
			get
			{
				return null;
			}
		}

		internal static string DeserializePolymorphicInterface
		{
			get
			{
				return null;
			}
		}

		internal static string SerializationConverterOnAttributeNotCompatible
		{
			get
			{
				return null;
			}
		}

		internal static string SerializationConverterOnAttributeInvalid
		{
			get
			{
				return null;
			}
		}

		internal static string SerializationConverterRead
		{
			get
			{
				return null;
			}
		}

		internal static string SerializationConverterNotCompatible
		{
			get
			{
				return null;
			}
		}

		internal static string ResolverTypeNotCompatible
		{
			get
			{
				return null;
			}
		}

		internal static string ResolverTypeInfoOptionsNotCompatible
		{
			get
			{
				return null;
			}
		}

		internal static string SerializationConverterWrite
		{
			get
			{
				return null;
			}
		}

		internal static string NamingPolicyReturnNull
		{
			get
			{
				return null;
			}
		}

		internal static string SerializationDuplicateAttribute
		{
			get
			{
				return null;
			}
		}

		internal static string SerializeUnableToSerialize
		{
			get
			{
				return null;
			}
		}

		internal static string FormatByte
		{
			get
			{
				return null;
			}
		}

		internal static string FormatInt16
		{
			get
			{
				return null;
			}
		}

		internal static string FormatSByte
		{
			get
			{
				return null;
			}
		}

		internal static string FormatUInt16
		{
			get
			{
				return null;
			}
		}

		internal static string SerializerCycleDetected
		{
			get
			{
				return null;
			}
		}

		internal static string InvalidLeadingZeroInNumber
		{
			get
			{
				return null;
			}
		}

		internal static string MetadataCannotParsePreservedObjectToImmutable
		{
			get
			{
				return null;
			}
		}

		internal static string MetadataDuplicateIdFound
		{
			get
			{
				return null;
			}
		}

		internal static string MetadataIdIsNotFirstProperty
		{
			get
			{
				return null;
			}
		}

		internal static string MetadataInvalidReferenceToValueType
		{
			get
			{
				return null;
			}
		}

		internal static string MetadataInvalidTokenAfterValues
		{
			get
			{
				return null;
			}
		}

		internal static string MetadataPreservedArrayFailed
		{
			get
			{
				return null;
			}
		}

		internal static string MetadataInvalidPropertyInArrayMetadata
		{
			get
			{
				return null;
			}
		}

		internal static string MetadataStandaloneValuesProperty
		{
			get
			{
				return null;
			}
		}

		internal static string MetadataReferenceCannotContainOtherProperties
		{
			get
			{
				return null;
			}
		}

		internal static string MetadataReferenceNotFound
		{
			get
			{
				return null;
			}
		}

		internal static string MetadataValueWasNotString
		{
			get
			{
				return null;
			}
		}

		internal static string MetadataInvalidPropertyWithLeadingDollarSign
		{
			get
			{
				return null;
			}
		}

		internal static string MetadataUnexpectedProperty
		{
			get
			{
				return null;
			}
		}

		internal static string UnmappedJsonProperty
		{
			get
			{
				return null;
			}
		}

		internal static string MetadataDuplicateTypeProperty
		{
			get
			{
				return null;
			}
		}

		internal static string MultipleMembersBindWithConstructorParameter
		{
			get
			{
				return null;
			}
		}

		internal static string ConstructorParamIncompleteBinding
		{
			get
			{
				return null;
			}
		}

		internal static string ObjectWithParameterizedCtorRefMetadataNotSupported
		{
			get
			{
				return null;
			}
		}

		internal static string SerializerConverterFactoryReturnsNull
		{
			get
			{
				return null;
			}
		}

		internal static string SerializationNotSupportedParentType
		{
			get
			{
				return null;
			}
		}

		internal static string ExtensionDataCannotBindToCtorParam
		{
			get
			{
				return null;
			}
		}

		internal static string BufferMaximumSizeExceeded
		{
			get
			{
				return null;
			}
		}

		internal static string CannotSerializeInvalidType
		{
			get
			{
				return null;
			}
		}

		internal static string SerializeTypeInstanceNotSupported
		{
			get
			{
				return null;
			}
		}

		internal static string JsonIncludeOnInaccessibleProperty
		{
			get
			{
				return null;
			}
		}

		internal static string CannotSerializeInvalidMember
		{
			get
			{
				return null;
			}
		}

		internal static string CannotPopulateCollection
		{
			get
			{
				return null;
			}
		}

		internal static string ConstructorContainsNullParameterNames
		{
			get
			{
				return null;
			}
		}

		internal static string DefaultIgnoreConditionAlreadySpecified
		{
			get
			{
				return null;
			}
		}

		internal static string DefaultIgnoreConditionInvalid
		{
			get
			{
				return null;
			}
		}

		internal static string DictionaryKeyTypeNotSupported
		{
			get
			{
				return null;
			}
		}

		internal static string IgnoreConditionOnValueTypeInvalid
		{
			get
			{
				return null;
			}
		}

		internal static string NumberHandlingOnPropertyInvalid
		{
			get
			{
				return null;
			}
		}

		internal static string ConverterCanConvertMultipleTypes
		{
			get
			{
				return null;
			}
		}

		internal static string MetadataReferenceOfTypeCannotBeAssignedToType
		{
			get
			{
				return null;
			}
		}

		internal static string DeserializeUnableToAssignValue
		{
			get
			{
				return null;
			}
		}

		internal static string DeserializeUnableToAssignNull
		{
			get
			{
				return null;
			}
		}

		internal static string SerializerConverterFactoryReturnsJsonConverterFactory
		{
			get
			{
				return null;
			}
		}

		internal static string SerializerConverterFactoryInvalidArgument
		{
			get
			{
				return null;
			}
		}

		internal static string NodeElementWrongType
		{
			get
			{
				return null;
			}
		}

		internal static string NodeElementCannotBeObjectOrArray
		{
			get
			{
				return null;
			}
		}

		internal static string NodeAlreadyHasParent
		{
			get
			{
				return null;
			}
		}

		internal static string NodeCycleDetected
		{
			get
			{
				return null;
			}
		}

		internal static string NodeUnableToConvert
		{
			get
			{
				return null;
			}
		}

		internal static string NodeUnableToConvertElement
		{
			get
			{
				return null;
			}
		}

		internal static string NodeValueNotAllowed
		{
			get
			{
				return null;
			}
		}

		internal static string NodeWrongType
		{
			get
			{
				return null;
			}
		}

		internal static string NodeParentWrongType
		{
			get
			{
				return null;
			}
		}

		internal static string NodeDuplicateKey
		{
			get
			{
				return null;
			}
		}

		internal static string SerializerContextOptionsReadOnly
		{
			get
			{
				return null;
			}
		}

		internal static string ConverterForPropertyMustBeValid
		{
			get
			{
				return null;
			}
		}

		internal static string NoMetadataForType
		{
			get
			{
				return null;
			}
		}

		internal static string AmbiguousMetadataForType
		{
			get
			{
				return null;
			}
		}

		internal static string CollectionIsReadOnly
		{
			get
			{
				return null;
			}
		}

		internal static string ArrayIndexNegative
		{
			get
			{
				return null;
			}
		}

		internal static string ArrayTooSmall
		{
			get
			{
				return null;
			}
		}

		internal static string NodeJsonObjectCustomConverterNotAllowedOnExtensionProperty
		{
			get
			{
				return null;
			}
		}

		internal static string NoMetadataForTypeProperties
		{
			get
			{
				return null;
			}
		}

		internal static string FieldCannotBeVirtual
		{
			get
			{
				return null;
			}
		}

		internal static string MissingFSharpCoreMember
		{
			get
			{
				return null;
			}
		}

		internal static string FSharpDiscriminatedUnionsNotSupported
		{
			get
			{
				return null;
			}
		}

		internal static string Polymorphism_BaseConverterDoesNotSupportMetadata
		{
			get
			{
				return null;
			}
		}

		internal static string Polymorphism_DerivedConverterDoesNotSupportMetadata
		{
			get
			{
				return null;
			}
		}

		internal static string Polymorphism_TypeDoesNotSupportPolymorphism
		{
			get
			{
				return null;
			}
		}

		internal static string Polymorphism_DerivedTypeIsNotSupported
		{
			get
			{
				return null;
			}
		}

		internal static string Polymorphism_DerivedTypeIsAlreadySpecified
		{
			get
			{
				return null;
			}
		}

		internal static string Polymorphism_TypeDicriminatorIdIsAlreadySpecified
		{
			get
			{
				return null;
			}
		}

		internal static string Polymorphism_InvalidCustomTypeDiscriminatorPropertyName
		{
			get
			{
				return null;
			}
		}

		internal static string Polymorphism_ConfigurationDoesNotSpecifyDerivedTypes
		{
			get
			{
				return null;
			}
		}

		internal static string Polymorphism_UnrecognizedTypeDiscriminator
		{
			get
			{
				return null;
			}
		}

		internal static string Polymorphism_RuntimeTypeNotSupported
		{
			get
			{
				return null;
			}
		}

		internal static string Polymorphism_RuntimeTypeDiamondAmbiguity
		{
			get
			{
				return null;
			}
		}

		internal static string InvalidJsonTypeInfoOperationForKind
		{
			get
			{
				return null;
			}
		}

		internal static string CreateObjectConverterNotCompatible
		{
			get
			{
				return null;
			}
		}

		internal static string JsonPropertyInfoBoundToDifferentParent
		{
			get
			{
				return null;
			}
		}

		internal static string JsonSerializerOptionsNoTypeInfoResolverSpecified
		{
			get
			{
				return null;
			}
		}

		internal static string JsonSerializerIsReflectionDisabled
		{
			get
			{
				return null;
			}
		}

		internal static string JsonPolymorphismOptionsAssociatedWithDifferentJsonTypeInfo
		{
			get
			{
				return null;
			}
		}

		internal static string JsonPropertyRequiredAndNotDeserializable
		{
			get
			{
				return null;
			}
		}

		internal static string JsonPropertyRequiredAndExtensionData
		{
			get
			{
				return null;
			}
		}

		internal static string JsonRequiredPropertiesMissing
		{
			get
			{
				return null;
			}
		}

		internal static string ObjectCreationHandlingPopulateNotSupportedByConverter
		{
			get
			{
				return null;
			}
		}

		internal static string ObjectCreationHandlingPropertyMustHaveAGetter
		{
			get
			{
				return null;
			}
		}

		internal static string ObjectCreationHandlingPropertyValueTypeMustHaveASetter
		{
			get
			{
				return null;
			}
		}

		internal static string ObjectCreationHandlingPropertyCannotAllowPolymorphicDeserialization
		{
			get
			{
				return null;
			}
		}

		internal static string ObjectCreationHandlingPropertyCannotAllowReadOnlyMember
		{
			get
			{
				return null;
			}
		}

		internal static string ObjectCreationHandlingPropertyCannotAllowReferenceHandling
		{
			get
			{
				return null;
			}
		}

		internal static string ObjectCreationHandlingPropertyDoesNotSupportParameterizedConstructors
		{
			get
			{
				return null;
			}
		}

		internal static string FormatInt128
		{
			get
			{
				return null;
			}
		}

		internal static string FormatUInt128
		{
			get
			{
				return null;
			}
		}

		internal static string FormatHalf
		{
			get
			{
				return null;
			}
		}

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
}
