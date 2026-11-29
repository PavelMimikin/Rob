namespace Game.Global.Analytics.Tpm;

public sealed class TpmInfo
{
	public static readonly TpmInfo Unknown;

	public string ManufacturerId { get; }

	public string SpecVersion { get; }

	public string FirmwareVersion { get; }

	public TpmInfo(string manufacturerId, string specVersion, string firmwareVersion)
	{
	}
}
