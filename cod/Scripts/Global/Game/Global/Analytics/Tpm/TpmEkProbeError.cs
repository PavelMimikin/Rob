using System.Runtime.CompilerServices;

namespace Game.Global.Analytics.Tpm
{
	public sealed class TpmEkProbeError
	{
		[CompilerGenerated]
		private readonly string _003CStage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CDomain_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CNativeCode_003Ek__BackingField;

		public string Stage
		{
			[CompilerGenerated]
			get
			{
				return _003CStage_003Ek__BackingField;
			}
		}

		public string Domain
		{
			[CompilerGenerated]
			get
			{
				return _003CDomain_003Ek__BackingField;
			}
		}

		public string NativeCode
		{
			[CompilerGenerated]
			get
			{
				return _003CNativeCode_003Ek__BackingField;
			}
		}

		public TpmEkProbeError(string stage, string domain, string nativeCode)
		{
		}
	}
}
