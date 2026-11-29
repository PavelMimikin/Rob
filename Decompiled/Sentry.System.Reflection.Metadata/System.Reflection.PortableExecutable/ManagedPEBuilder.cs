using System.Collections.Generic;
using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;

namespace System.Reflection.PortableExecutable;

internal class ManagedPEBuilder : PEBuilder
{
	public const int ManagedResourcesDataAlignment = 8;

	public const int MappedFieldDataAlignment = 8;

	private const int DefaultStrongNameSignatureSize = 128;

	private const string TextSectionName = ".text";

	private const string ResourceSectionName = ".rsrc";

	private const string RelocationSectionName = ".reloc";

	private readonly PEDirectoriesBuilder _peDirectoriesBuilder;

	private readonly MetadataRootBuilder _metadataRootBuilder;

	private readonly BlobBuilder _ilStream;

	private readonly BlobBuilder _mappedFieldDataOpt;

	private readonly BlobBuilder _managedResourcesOpt;

	private readonly ResourceSectionBuilder _nativeResourcesOpt;

	private readonly int _strongNameSignatureSize;

	private readonly MethodDefinitionHandle _entryPointOpt;

	private readonly DebugDirectoryBuilder _debugDirectoryBuilderOpt;

	private readonly CorFlags _corFlags;

	private int _lazyEntryPointAddress;

	private Blob _lazyStrongNameSignature;

	public ManagedPEBuilder(PEHeaderBuilder header, MetadataRootBuilder metadataRootBuilder, BlobBuilder ilStream, BlobBuilder? mappedFieldData = null, BlobBuilder? managedResources = null, ResourceSectionBuilder? nativeResources = null, DebugDirectoryBuilder? debugDirectoryBuilder = null, int strongNameSignatureSize = 128, MethodDefinitionHandle entryPoint = default(MethodDefinitionHandle), CorFlags flags = CorFlags.ILOnly, Func<IEnumerable<Blob>, BlobContentId>? deterministicIdProvider = null)
		: base(null, null)
	{
	}

	private DebugDirectoryBuilder CreateDefaultDebugDirectoryBuilder()
	{
		return null;
	}

	protected override ImmutableArray<Section> CreateSections()
	{
		return default;
	}

	protected override BlobBuilder SerializeSection(string name, SectionLocation location)
	{
		return null;
	}

	private BlobBuilder SerializeTextSection(SectionLocation location)
	{
		return null;
	}

	private BlobBuilder SerializeResourceSection(SectionLocation location)
	{
		return null;
	}

	private BlobBuilder SerializeRelocationSection(SectionLocation location)
	{
		return null;
	}

	private static void WriteRelocationSection(BlobBuilder builder, Machine machine, int entryPointAddress)
	{
	}

	protected internal override PEDirectoriesBuilder GetDirectories()
	{
		return null;
	}

	public void Sign(BlobBuilder peImage, Func<IEnumerable<Blob>, byte[]> signatureProvider)
	{
	}
}
