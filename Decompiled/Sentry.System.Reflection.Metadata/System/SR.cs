using System.Resources;

namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys;

	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => null;

	internal static string ImageTooSmall => null;

	internal static string InvalidCorHeaderSize => null;

	internal static string InvalidHandle => null;

	internal static string UnexpectedHandleKind => null;

	internal static string UnexpectedOpCode => null;

	internal static string InvalidLocalSignatureToken => null;

	internal static string InvalidMetadataSectionSpan => null;

	internal static string InvalidMethodHeader1 => null;

	internal static string InvalidMethodHeader2 => null;

	internal static string InvalidPESignature => null;

	internal static string InvalidSehHeader => null;

	internal static string InvalidToken => null;

	internal static string MetadataImageDoesNotRepresentAnAssembly => null;

	internal static string StandaloneDebugMetadataImageDoesNotContainModuleTable => null;

	internal static string PEImageNotAvailable => null;

	internal static string MissingDataDirectory => null;

	internal static string NotMetadataHeapHandle => null;

	internal static string NotMetadataTableOrUserStringHandle => null;

	internal static string SectionTooSmall => null;

	internal static string StreamMustSupportReadAndSeek => null;

	internal static string UnknownFileFormat => null;

	internal static string UnknownPEMagicValue => null;

	internal static string MetadataTableNotSorted => null;

	internal static string ModuleTableInvalidNumberOfRows => null;

	internal static string UnknownTables => null;

	internal static string IllegalTablesInCompressedMetadataStream => null;

	internal static string TableRowCountSpaceTooSmall => null;

	internal static string OutOfBoundsRead => null;

	internal static string OutOfBoundsWrite => null;

	internal static string MetadataHeaderTooSmall => null;

	internal static string MetadataSignature => null;

	internal static string NotEnoughSpaceForVersionString => null;

	internal static string StreamHeaderTooSmall => null;

	internal static string NotEnoughSpaceForStreamHeaderName => null;

	internal static string NotEnoughSpaceForStringStream => null;

	internal static string NotEnoughSpaceForBlobStream => null;

	internal static string NotEnoughSpaceForGUIDStream => null;

	internal static string NotEnoughSpaceForMetadataStream => null;

	internal static string InvalidMetadataStreamFormat => null;

	internal static string MetadataTablesTooSmall => null;

	internal static string MetadataTableHeaderTooSmall => null;

	internal static string WinMDMissingMscorlibRef => null;

	internal static string UnexpectedStreamEnd => null;

	internal static string InvalidMethodRva => null;

	internal static string CantGetOffsetForVirtualHeapHandle => null;

	internal static string InvalidNumberOfSections => null;

	internal static string InvalidSignature => null;

	internal static string PEImageDoesNotHaveMetadata => null;

	internal static string InvalidCodedIndex => null;

	internal static string InvalidCompressedInteger => null;

	internal static string InvalidDocumentName => null;

	internal static string RowIdOrHeapOffsetTooLarge => null;

	internal static string EnCMapNotSorted => null;

	internal static string InvalidSerializedString => null;

	internal static string StreamTooLarge => null;

	internal static string ImageTooSmallOrContainsInvalidOffsetOrCount => null;

	internal static string MetadataStringDecoderEncodingMustBeUtf8 => null;

	internal static string InvalidConstantValue => null;

	internal static string InvalidConstantValueOfType => null;

	internal static string InvalidImportDefinitionKind => null;

	internal static string ValueTooLarge => null;

	internal static string BlobTooLarge => null;

	internal static string InvalidTypeSize => null;

	internal static string HandleBelongsToFutureGeneration => null;

	internal static string InvalidRowCount => null;

	internal static string InvalidEntryPointToken => null;

	internal static string TooManySubnamespaces => null;

	internal static string TooManyExceptionRegions => null;

	internal static string SequencePointValueOutOfRange => null;

	internal static string InvalidDirectoryRVA => null;

	internal static string InvalidDirectorySize => null;

	internal static string InvalidDebugDirectoryEntryCharacteristics => null;

	internal static string UnexpectedCodeViewDataSignature => null;

	internal static string UnexpectedEmbeddedPortablePdbDataSignature => null;

	internal static string InvalidPdbChecksumDataFormat => null;

	internal static string UnexpectedSignatureHeader => null;

	internal static string UnexpectedSignatureHeader2 => null;

	internal static string NotTypeDefOrRefHandle => null;

	internal static string UnexpectedSignatureTypeCode => null;

	internal static string SignatureTypeSequenceMustHaveAtLeastOneElement => null;

	internal static string NotTypeDefOrRefOrSpecHandle => null;

	internal static string UnexpectedDebugDirectoryType => null;

	internal static string HeapSizeLimitExceeded => null;

	internal static string BuilderMustAligned => null;

	internal static string BuilderAlreadyLinked => null;

	internal static string ReturnedBuilderSizeTooSmall => null;

	internal static string SignatureNotVarArg => null;

	internal static string LabelDoesntBelongToBuilder => null;

	internal static string ControlFlowBuilderNotAvailable => null;

	internal static string BaseReaderMustBeFullMetadataReader => null;

	internal static string ModuleAlreadyAdded => null;

	internal static string AssemblyAlreadyAdded => null;

	internal static string ExpectedListOfSize => null;

	internal static string ExpectedArrayOfSize => null;

	internal static string ExpectedNonEmptyList => null;

	internal static string ExpectedNonEmptyArray => null;

	internal static string ExpectedNonEmptyString => null;

	internal static string ReadersMustBeDeltaReaders => null;

	internal static string SignatureProviderReturnedInvalidSignature => null;

	internal static string UnknownSectionName => null;

	internal static string HashTooShort => null;

	internal static string UnexpectedArrayLength => null;

	internal static string ValueMustBeMultiple => null;

	internal static string MustNotReturnNull => null;

	internal static string MetadataVersionTooLong => null;

	internal static string RowCountMustBeZero => null;

	internal static string RowCountOutOfRange => null;

	internal static string SizeMismatch => null;

	internal static string DataTooBig => null;

	internal static string UnsupportedFormatVersion => null;

	internal static string DistanceBetweenInstructionAndLabelTooBig => null;

	internal static string LabelNotMarked => null;

	internal static string MethodHasNoExceptionRegions => null;

	internal static string InvalidExceptionRegionBounds => null;

	internal static string UnexpectedValue => null;

	internal static string UnexpectedValueUnknownType => null;

	internal static string UnreachableLocation => null;

	private static bool UsingResourceKeys()
	{
		return false;
	}

	internal static string GetResourceString(string resourceKey, string? defaultString = null)
	{
		return null;
	}

	internal static string Format(string resourceFormat, object? p1)
	{
		return null;
	}

	internal static string Format(string resourceFormat, object? p1, object? p2)
	{
		return null;
	}

	internal static string? Format(string resourceFormat, object? p1, object? p2, object? p3)
	{
		return null;
	}

	internal static string Format(string resourceFormat, params object?[]? args)
	{
		return null;
	}

	internal static string Format(IFormatProvider? provider, string resourceFormat, object? p1)
	{
		return null;
	}

	internal static string? Format(IFormatProvider? provider, string resourceFormat, object? p1, object? p2)
	{
		return null;
	}

	internal static string? Format(IFormatProvider? provider, string resourceFormat, object? p1, object? p2, object? p3)
	{
		return null;
	}

	internal static string Format(IFormatProvider? provider, string resourceFormat, params object?[]? args)
	{
		return null;
	}
}
