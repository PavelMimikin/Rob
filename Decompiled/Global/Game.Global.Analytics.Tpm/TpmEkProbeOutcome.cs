using System;
using Game.Global.Analytics.Tpm.Native;

namespace Game.Global.Analytics.Tpm;

public sealed class TpmEkProbeOutcome
{
	public string Stage { get; }

	public string Source { get; }

	public TpmEkProbeOutcomeKind Kind { get; }

	public NativeError Error { get; }

	public bool IsBlocking => false;

	public TpmEkProbeOutcome(string stage, string source, TpmEkProbeOutcomeKind kind, NativeError error)
	{
	}

	public static TpmEkProbeOutcome Found(string source)
	{
		return null;
	}

	public static TpmEkProbeOutcome Empty(string stage, string source)
	{
		return null;
	}

	public static TpmEkProbeOutcome FromNative(string stage, string source, NativeError error)
	{
		return null;
	}

	public static TpmEkProbeOutcome FromException(string stage, string source, Exception exception)
	{
		return null;
	}

	public string ToStatus()
	{
		return null;
	}

	public TpmEkProbeError ToError()
	{
		return null;
	}
}
