using System.Collections.Generic;
using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class DebugDirectoryBuilder
	{
		private struct Entry
		{
			public uint Stamp;

			public uint Version;

			public System.Reflection.PortableExecutable.DebugDirectoryEntryType Type;

			public int DataSize;
		}

		private readonly List<Entry> _entries;

		private readonly BlobBuilder _dataBuilder;

		internal int TableSize
		{
			get
			{
				return 0;
			}
		}

		internal int Size
		{
			get
			{
				return 0;
			}
		}

		internal void AddEntry(System.Reflection.PortableExecutable.DebugDirectoryEntryType type, uint version, uint stamp, int dataSize)
		{
		}

		public void AddEntry(System.Reflection.PortableExecutable.DebugDirectoryEntryType type, uint version, uint stamp)
		{
		}

		public void AddEntry<TData>(System.Reflection.PortableExecutable.DebugDirectoryEntryType type, uint version, uint stamp, TData data, Action<BlobBuilder, TData> dataSerializer)
		{
		}

		public void AddCodeViewEntry(string pdbPath, System.Reflection.Metadata.BlobContentId pdbContentId, ushort portablePdbVersion)
		{
		}

		internal void AddCodeViewEntry(string pdbPath, System.Reflection.Metadata.BlobContentId pdbContentId, ushort portablePdbVersion, int age)
		{
		}

		public void AddReproducibleEntry()
		{
		}

		private static int WriteCodeViewData(BlobBuilder builder, string pdbPath, Guid pdbGuid, int age)
		{
			return 0;
		}

		[NullableContext(0)]
		public void AddPdbChecksumEntry([Nullable(1)] string algorithmName, System.Collections.Immutable.ImmutableArray<byte> checksum)
		{
		}

		private static int WritePdbChecksumData(BlobBuilder builder, string algorithmName, System.Collections.Immutable.ImmutableArray<byte> checksum)
		{
			return 0;
		}

		internal void Serialize(BlobBuilder builder, SectionLocation sectionLocation, int sectionOffset)
		{
		}

		public void AddEmbeddedPortablePdbEntry(BlobBuilder debugMetadata, ushort portablePdbVersion)
		{
		}

		private static int WriteEmbeddedPortablePdbData(BlobBuilder builder, BlobBuilder debugMetadata)
		{
			return 0;
		}
	}
}
