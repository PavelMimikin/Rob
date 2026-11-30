using System.Collections.Generic;
using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	[NullableContext(1)]
	[Nullable(0)]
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

		private readonly System.Reflection.Metadata.MethodDefinitionHandle _entryPointOpt;

		private readonly DebugDirectoryBuilder _debugDirectoryBuilderOpt;

		private readonly System.Reflection.PortableExecutable.CorFlags _corFlags;

		private int _lazyEntryPointAddress;

		private Blob _lazyStrongNameSignature;

		[NullableContext(2)]
		public ManagedPEBuilder([Nullable(1)] PEHeaderBuilder header, [Nullable(1)] MetadataRootBuilder metadataRootBuilder, [Nullable(1)] BlobBuilder ilStream, BlobBuilder mappedFieldData = null, BlobBuilder managedResources = null, ResourceSectionBuilder nativeResources = null, DebugDirectoryBuilder debugDirectoryBuilder = null, int strongNameSignatureSize = 128, System.Reflection.Metadata.MethodDefinitionHandle entryPoint = default(System.Reflection.Metadata.MethodDefinitionHandle), System.Reflection.PortableExecutable.CorFlags flags = System.Reflection.PortableExecutable.CorFlags.ILOnly, [Nullable(new byte[] { 2, 1 })] Func<IEnumerable<Blob>, System.Reflection.Metadata.BlobContentId> deterministicIdProvider = null)
			: base(null, null)
		{
		}

		private DebugDirectoryBuilder CreateDefaultDebugDirectoryBuilder()
		{
			return null;
		}

		[NullableContext(0)]
		protected override System.Collections.Immutable.ImmutableArray<Section> CreateSections()
		{
			return default(System.Collections.Immutable.ImmutableArray<Section>);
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

		private static void WriteRelocationSection(BlobBuilder builder, System.Reflection.PortableExecutable.Machine machine, int entryPointAddress)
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
}
