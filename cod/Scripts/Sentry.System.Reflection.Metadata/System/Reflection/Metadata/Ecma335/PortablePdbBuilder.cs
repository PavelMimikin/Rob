using System.Collections.Generic;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class PortablePdbBuilder
	{
		private Blob _pdbIdBlob;

		private readonly System.Reflection.Metadata.MethodDefinitionHandle _entryPoint;

		private readonly MetadataBuilder _builder;

		private readonly SerializedMetadata _serializedMetadata;

		[CompilerGenerated]
		private readonly Func<IEnumerable<Blob>, System.Reflection.Metadata.BlobContentId> _003CIdProvider_003Ek__BackingField;

		public string MetadataVersion
		{
			get
			{
				return null;
			}
		}

		public ushort FormatVersion
		{
			get
			{
				return 0;
			}
		}

		public Func<IEnumerable<Blob>, System.Reflection.Metadata.BlobContentId> IdProvider
		{
			[CompilerGenerated]
			get
			{
				return _003CIdProvider_003Ek__BackingField;
			}
		}

		[NullableContext(0)]
		public PortablePdbBuilder([Nullable(1)] MetadataBuilder tablesAndHeaps, System.Collections.Immutable.ImmutableArray<int> typeSystemRowCounts, System.Reflection.Metadata.MethodDefinitionHandle entryPoint, [Nullable(new byte[] { 2, 1 })] Func<IEnumerable<Blob>, System.Reflection.Metadata.BlobContentId> idProvider = null)
		{
		}

		private static void ValidateTypeSystemRowCounts(System.Collections.Immutable.ImmutableArray<int> typeSystemRowCounts)
		{
		}

		private void SerializeStandalonePdbStream(BlobBuilder builder)
		{
		}

		public System.Reflection.Metadata.BlobContentId Serialize(BlobBuilder builder)
		{
			return default(System.Reflection.Metadata.BlobContentId);
		}
	}
}
