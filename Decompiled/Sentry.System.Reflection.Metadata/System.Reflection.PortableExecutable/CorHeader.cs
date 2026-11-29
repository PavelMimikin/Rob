namespace System.Reflection.PortableExecutable;

internal sealed class CorHeader
{
	public ushort MajorRuntimeVersion { get; }

	public ushort MinorRuntimeVersion { get; }

	public DirectoryEntry MetadataDirectory { get; }

	public CorFlags Flags { get; }

	public int EntryPointTokenOrRelativeVirtualAddress { get; }

	public DirectoryEntry ResourcesDirectory { get; }

	public DirectoryEntry StrongNameSignatureDirectory { get; }

	public DirectoryEntry CodeManagerTableDirectory { get; }

	public DirectoryEntry VtableFixupsDirectory { get; }

	public DirectoryEntry ExportAddressTableJumpsDirectory { get; }

	public DirectoryEntry ManagedNativeHeaderDirectory { get; }

	internal CorHeader(ref PEBinaryReader reader)
	{
	}
}
