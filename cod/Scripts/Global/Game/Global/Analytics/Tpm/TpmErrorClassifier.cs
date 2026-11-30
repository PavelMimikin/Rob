using Game.Global.Analytics.Tpm.Native;

namespace Game.Global.Analytics.Tpm
{
	public static class TpmErrorClassifier
	{
		private const uint EAccessDenied = 2147942405u;

		private const uint HResultFileNotFound = 2147942402u;

		private const uint HResultNotFound = 2147943568u;

		private const uint HResultNotSupported = 2147942450u;

		private const uint NtePerm = 2148073488u;

		private const uint NteNotFound = 2148073489u;

		private const uint NteBadProvider = 2148073491u;

		private const uint NteBadKeyset = 2148073494u;

		private const uint NteProviderDllFail = 2148073501u;

		private const uint NteProvDllNotFound = 2148073502u;

		private const uint NteSilentContext = 2148073506u;

		private const uint NteNotSupported = 2148073513u;

		private const uint NteDeviceNotReady = 2148073520u;

		private const uint NteDeviceNotFound = 2148073525u;

		private const uint CryptENotFound = 2148081668u;

		private const uint Tpm20EHandle = 2150105227u;

		private const uint TpmECommandBlocked = 2150106112u;

		private const uint TbsEServiceNotRunning = 2150121480u;

		private const uint TbsEServiceStartPending = 2150121483u;

		private const uint TbsETpmNotFound = 2150121487u;

		private const uint TbsEServiceDisabled = 2150121488u;

		private const uint TbsEAccessDenied = 2150121490u;

		private const uint TpmEPcpDeviceNotReady = 2150171649u;

		private const uint TpmEPcpNotSupported = 2150171653u;

		private const uint ErrorNotFound = 1168u;

		private const uint ErrorFileNotFound = 2u;

		private const uint ErrorAccessDenied = 5u;

		private const uint TpmFormatOneMask = 128u;

		private const uint TpmFormatOneErrorMask = 63u;

		private const uint TpmRcHandleNumber = 11u;

		private const uint TpmRcCommandBlocked = 1024u;

		private const uint TpmRcAuthUnavailable = 303u;

		private const uint TpmRcNvLocked = 328u;

		private const uint TpmRcNvAuthorization = 329u;

		private const uint TpmRcNvUninitialized = 330u;

		public static TpmEkProbeOutcomeKind Classify(NativeError error)
		{
			return TpmEkProbeOutcomeKind.Found;
		}

		private static TpmEkProbeOutcomeKind ClassifyResult(uint code)
		{
			return TpmEkProbeOutcomeKind.Found;
		}

		private static TpmEkProbeOutcomeKind ClassifyTpmResponse(uint code)
		{
			return TpmEkProbeOutcomeKind.Found;
		}
	}
}
