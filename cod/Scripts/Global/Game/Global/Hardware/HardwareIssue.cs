namespace Game.Global.Hardware
{
	public enum HardwareIssue
	{
		None = 0,
		NoAvx2 = 1,
		OutdatedIntelMicrocode = 2,
		NoGraphicsDriver = 3,
		WeakGraphics = 4,
		LowSystemMemory = 5,
		LowProcessorCount = 6,
		OutdatedOperatingSystem = 7,
		NoComputeShaders = 8
	}
}
