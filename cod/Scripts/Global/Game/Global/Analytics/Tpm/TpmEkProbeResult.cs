using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Game.Global.Analytics.Tpm
{
	public sealed class TpmEkProbeResult
	{
		[CompilerGenerated]
		private readonly string _003CStatus_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CProbeVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CWindowsVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CSource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CDurationMs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TpmInfo _003CTpm_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<string> _003CEkCertificates_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<string> _003CIntermediateCertificates_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TpmEkProbeError _003CError_003Ek__BackingField;

		public string Status
		{
			[CompilerGenerated]
			get
			{
				return _003CStatus_003Ek__BackingField;
			}
		}

		public string ProbeVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CProbeVersion_003Ek__BackingField;
			}
		}

		public string WindowsVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CWindowsVersion_003Ek__BackingField;
			}
		}

		public string Source
		{
			[CompilerGenerated]
			get
			{
				return _003CSource_003Ek__BackingField;
			}
		}

		public long DurationMs
		{
			[CompilerGenerated]
			get
			{
				return _003CDurationMs_003Ek__BackingField;
			}
		}

		public TpmInfo Tpm
		{
			[CompilerGenerated]
			get
			{
				return _003CTpm_003Ek__BackingField;
			}
		}

		public IReadOnlyList<string> EkCertificates
		{
			[CompilerGenerated]
			get
			{
				return _003CEkCertificates_003Ek__BackingField;
			}
		}

		public IReadOnlyList<string> IntermediateCertificates
		{
			[CompilerGenerated]
			get
			{
				return _003CIntermediateCertificates_003Ek__BackingField;
			}
		}

		public TpmEkProbeError Error
		{
			[CompilerGenerated]
			get
			{
				return _003CError_003Ek__BackingField;
			}
		}

		public TpmEkProbeResult(string status, string windowsVersion, string source, long durationMs, TpmInfo tpm, IReadOnlyList<string> ekCertificates, IReadOnlyList<string> intermediateCertificates, TpmEkProbeError error)
		{
		}
	}
}
