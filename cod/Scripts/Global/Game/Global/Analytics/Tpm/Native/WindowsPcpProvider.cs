using System;

namespace Game.Global.Analytics.Tpm.Native
{
	public sealed class WindowsPcpProvider : IPcpProvider, IDisposable
	{
		private const uint MaxBytesPropertySize = 4096u;

		private const int MaxEncodedCertificateSize = 65536;

		private IntPtr _handle;

		public WindowsPcpProvider(IntPtr handle)
		{
		}

		public NativeResult<byte[]> GetBytesProperty(string property)
		{
			return default(NativeResult<byte[]>);
		}

		public CertificateStoreResult ReadCertificateStore(string property)
		{
			return null;
		}

		public void Dispose()
		{
		}

		private static CertificateStoreResult EnumerateCertificates(IntPtr store)
		{
			return null;
		}

		private static bool IsEnumerationEnd(uint lastError)
		{
			return false;
		}

		private static byte[] CopyEncodedCertificate(IntPtr certificateContext)
		{
			return null;
		}
	}
}
