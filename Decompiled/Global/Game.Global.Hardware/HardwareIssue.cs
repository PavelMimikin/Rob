namespace Game.Global.Hardware;

public enum HardwareIssue
{
	None,
	NoAvx2,
	OutdatedIntelMicrocode,
	NoGraphicsDriver,
	WeakGraphics,
	LowSystemMemory,
	LowProcessorCount,
	OutdatedOperatingSystem,
	NoComputeShaders
}
