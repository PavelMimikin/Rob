using System.Collections.Generic;

namespace Game.Global.Analytics.Tpm.Native;

public sealed class CertificateStoreResult
{
	public IReadOnlyList<byte[]> Certificates { get; }

	public string FailedStage { get; }

	public NativeError Error { get; }

	public bool IsSuccess => false;

	private CertificateStoreResult(IReadOnlyList<byte[]> certificates, string failedStage, NativeError error)
	{
	}

	public static CertificateStoreResult Success(IReadOnlyList<byte[]> certificates)
	{
		return null;
	}

	public static CertificateStoreResult Fail(string stage, NativeError error)
	{
		return null;
	}
}
