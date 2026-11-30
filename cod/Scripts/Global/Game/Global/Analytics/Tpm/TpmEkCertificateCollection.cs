using System.Collections.Generic;
using Game.Global.Analytics.Tpm.Certificates;

namespace Game.Global.Analytics.Tpm
{
	public sealed class TpmEkCertificateCollection
	{
		private readonly List<string> _ekCertificates;

		private readonly List<string> _intermediateCertificates;

		private readonly HashSet<string> _knownCertificates;

		private readonly List<TpmEkProbeOutcome> _outcomes;

		public IReadOnlyList<string> EkCertificates
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyList<string> IntermediateCertificates
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyList<TpmEkProbeOutcome> Outcomes
		{
			get
			{
				return null;
			}
		}

		public string EkSource { get; private set; }

		public void AddOutcome(TpmEkProbeOutcome outcome)
		{
		}

		public int AddFromEkSource(IReadOnlyList<byte[]> certificates, string source, bool requireParsable)
		{
			return 0;
		}

		public void AddIntermediates(IReadOnlyList<byte[]> certificates)
		{
		}

		private void AddIntermediate(string encoded, DerCertificate certificate)
		{
		}
	}
}
