using System.Collections.Immutable;

namespace System.Reflection.PortableExecutable;

internal readonly struct PdbChecksumDebugDirectoryData
{
	public string AlgorithmName { get; } = null;

	public ImmutableArray<byte> Checksum { get; } = default;

	internal PdbChecksumDebugDirectoryData(string algorithmName, ImmutableArray<byte> checksum)
	{
	}
}
