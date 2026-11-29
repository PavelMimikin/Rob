namespace Game.Global.Analytics.Tpm;

public sealed class TpmEkProbeError
{
	public string Stage { get; }

	public string Domain { get; }

	public string NativeCode { get; }

	public TpmEkProbeError(string stage, string domain, string nativeCode)
	{
	}
}
