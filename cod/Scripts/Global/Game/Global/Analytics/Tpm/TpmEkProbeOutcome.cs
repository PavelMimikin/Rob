using System;
using System.Runtime.CompilerServices;
using Game.Global.Analytics.Tpm.Native;

namespace Game.Global.Analytics.Tpm
{
	public sealed class TpmEkProbeOutcome
	{
		[CompilerGenerated]
		private readonly string _003CStage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CSource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TpmEkProbeOutcomeKind _003CKind_003Ek__BackingField;

		[CompilerGenerated]
		private readonly NativeError _003CError_003Ek__BackingField;

		public string Stage
		{
			[CompilerGenerated]
			get
			{
				return _003CStage_003Ek__BackingField;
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

		public TpmEkProbeOutcomeKind Kind
		{
			[CompilerGenerated]
			get
			{
				return _003CKind_003Ek__BackingField;
			}
		}

		public NativeError Error
		{
			[CompilerGenerated]
			get
			{
				return _003CError_003Ek__BackingField;
			}
		}

		public bool IsBlocking
		{
			get
			{
				return false;
			}
		}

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
}
