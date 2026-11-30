using System;

namespace Game.Global.Analytics.Tpm.Native
{
	public interface IPcpProvider : IDisposable
	{
		NativeResult<byte[]> GetBytesProperty(string property);

		CertificateStoreResult ReadCertificateStore(string property);
	}
}
