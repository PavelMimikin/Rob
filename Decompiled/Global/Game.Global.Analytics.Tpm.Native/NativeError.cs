namespace Game.Global.Analytics.Tpm.Native;

public sealed class NativeError
{
	public string Domain { get; }

	public uint? Code { get; }

	public NativeError(string domain, uint? code)
	{
	}

	public static NativeError Managed()
	{
		return null;
	}
}
