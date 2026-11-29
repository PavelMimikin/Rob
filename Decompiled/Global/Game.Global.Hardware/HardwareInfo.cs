namespace Game.Global.Hardware;

public class HardwareInfo
{
	private const string _unknownValue = "unknown";

	public bool HasAvx2 { get; }

	public string ProcessorVendor { get; }

	public string ProcessorName { get; }

	public string ProcessorIdentifier { get; }

	public uint MicrocodeRevision { get; }

	public int ProcessorCount { get; }

	public int SystemMemoryMb { get; }

	public int GraphicsVendorId { get; }

	public int GraphicsMemoryMb { get; }

	public int GraphicsShaderLevel { get; }

	public bool SupportsComputeShaders { get; }

	public int OperatingSystemMajorVersion { get; }

	public string BiosVersion { get; }

	public string BiosReleaseDate { get; }

	public HardwareInfo(bool hasAvx2, string processorVendor, string processorName, string processorIdentifier, uint microcodeRevision, int processorCount, int systemMemoryMb, int graphicsVendorId, int graphicsMemoryMb, int graphicsShaderLevel, bool supportsComputeShaders, int operatingSystemMajorVersion, string biosVersion, string biosReleaseDate)
	{
	}
}
