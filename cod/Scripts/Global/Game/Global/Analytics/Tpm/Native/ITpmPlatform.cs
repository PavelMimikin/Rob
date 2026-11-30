namespace Game.Global.Analytics.Tpm.Native
{
	public interface ITpmPlatform
	{
		bool IsSupported { get; }

		string GetWindowsVersion();

		NativeResult<uint> GetTpmVersion();

		NativeResult<IPcpProvider> OpenPcpProvider();

		NativeResult<ITbsContext> OpenTbsContext();
	}
}
