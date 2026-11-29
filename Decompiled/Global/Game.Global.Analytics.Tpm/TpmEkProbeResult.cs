using System.Collections.Generic;

namespace Game.Global.Analytics.Tpm;

public sealed class TpmEkProbeResult
{
	public string Status { get; }

	public string ProbeVersion { get; }

	public string WindowsVersion { get; }

	public string Source { get; }

	public long DurationMs { get; }

	public TpmInfo Tpm { get; }

	public IReadOnlyList<string> EkCertificates { get; }

	public IReadOnlyList<string> IntermediateCertificates { get; }

	public TpmEkProbeError Error { get; }

	public TpmEkProbeResult(string status, string windowsVersion, string source, long durationMs, TpmInfo tpm, IReadOnlyList<string> ekCertificates, IReadOnlyList<string> intermediateCertificates, TpmEkProbeError error)
	{
	}
}
