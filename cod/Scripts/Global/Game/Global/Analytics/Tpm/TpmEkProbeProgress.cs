using System.Collections.Generic;

namespace Game.Global.Analytics.Tpm
{
	public sealed class TpmEkProbeProgress
	{
		private readonly object _lock;

		private string _stage;

		private string _source;

		private string _windowsVersion;

		private TpmInfo _tpm;

		private IReadOnlyList<string> _ekCertificates;

		private string _ekSource;

		public string Stage
		{
			get
			{
				return null;
			}
		}

		public string Source
		{
			get
			{
				return null;
			}
		}

		public string WindowsVersion
		{
			get
			{
				return null;
			}
		}

		public TpmInfo Tpm
		{
			get
			{
				return null;
			}
		}

		public void SetStage(string stage, string source)
		{
		}

		public void SetWindowsVersion(string windowsVersion)
		{
		}

		public void SetTpm(TpmInfo tpm)
		{
		}

		public void SetEkCertificates(IReadOnlyList<string> ekCertificates, string source)
		{
		}

		public TpmEkProbeResult CreateTimeoutResult(long durationMs)
		{
			return null;
		}
	}
}
