namespace Game.Global.Analytics.Tpm.Native;

public sealed class UnsupportedTpmPlatform : ITpmPlatform
{
	public bool IsSupported => false;

	public string GetWindowsVersion()
	{
		return null;
	}

	public NativeResult<uint> GetTpmVersion()
	{
		return default;
	}

	public NativeResult<IPcpProvider> OpenPcpProvider()
	{
		return default;
	}

	public NativeResult<ITbsContext> OpenTbsContext()
	{
		return default;
	}
}
