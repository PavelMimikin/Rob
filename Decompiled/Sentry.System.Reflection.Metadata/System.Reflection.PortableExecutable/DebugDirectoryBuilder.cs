using System.Collections.Generic;
using System.Collections.Immutable;
using System.Reflection.Metadata;

namespace System.Reflection.PortableExecutable;

internal sealed class DebugDirectoryBuilder
{
	private struct Entry
	{
		public uint Stamp;

		public uint Version;

		public DebugDirectoryEntryType Type;

		public int DataSize;
	}

	private readonly List<Entry> _entries;

	private readonly BlobBuilder _dataBuilder;

	internal int TableSize => 0;

	internal int Size => 0;

	internal void AddEntry(DebugDirectoryEntryType type, uint version, uint stamp, int dataSize)
	{
	}

	public void AddEntry(DebugDirectoryEntryType type, uint version, uint stamp)
	{
	}

	public void AddEntry<TData>(DebugDirectoryEntryType type, uint version, uint stamp, TData data, Action<BlobBuilder, TData> dataSerializer) where TData : notnull
	{
	}

	public void AddCodeViewEntry(string pdbPath, BlobContentId pdbContentId, ushort portablePdbVersion)
	{
	}

	internal void AddCodeViewEntry(string pdbPath, BlobContentId pdbContentId, ushort portablePdbVersion, int age)
	{
	}

	public void AddReproducibleEntry()
	{
	}

	private static int WriteCodeViewData(BlobBuilder builder, string pdbPath, Guid pdbGuid, int age)
	{
		return 0;
	}

	public void AddPdbChecksumEntry(string algorithmName, ImmutableArray<byte> checksum)
	{
	}

	private static int WritePdbChecksumData(BlobBuilder builder, string algorithmName, ImmutableArray<byte> checksum)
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
