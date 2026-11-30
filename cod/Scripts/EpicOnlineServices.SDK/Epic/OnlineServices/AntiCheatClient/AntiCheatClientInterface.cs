using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient
{
	public sealed class AntiCheatClientInterface : Handle
	{
		public const int ADDEXTERNALINTEGRITYCATALOG_API_LATEST = 1;

		public const int ADDNOTIFYCLIENTINTEGRITYVIOLATED_API_LATEST = 1;

		public const int ADDNOTIFYMESSAGETOPEER_API_LATEST = 1;

		public const int ADDNOTIFYMESSAGETOSERVER_API_LATEST = 1;

		public const int ADDNOTIFYPEERACTIONREQUIRED_API_LATEST = 1;

		public const int ADDNOTIFYPEERAUTHSTATUSCHANGED_API_LATEST = 1;

		public const int BEGINSESSION_API_LATEST = 3;

		public const int ENDSESSION_API_LATEST = 1;

		public const int GETMODULEBUILDID_API_LATEST = 1;

		public const int GETPROTECTMESSAGEOUTPUTLENGTH_API_LATEST = 1;

		public const int GETSYSTEMREQUIREMENTSTATUS_API_LATEST = 1;

		public const int ONMESSAGETOPEERCALLBACK_MAX_MESSAGE_SIZE = 512;

		public const int ONMESSAGETOSERVERCALLBACK_MAX_MESSAGE_SIZE = 512;

		public static readonly IntPtr PEER_SELF;

		public const int POLLSTATUS_API_LATEST = 1;

		public const int PROTECTMESSAGE_API_LATEST = 1;

		public const int RECEIVEMESSAGEFROMPEER_API_LATEST = 1;

		public const int RECEIVEMESSAGEFROMSERVER_API_LATEST = 1;

		public const int REGISTERPEER_API_LATEST = 3;

		public const int REGISTERPEER_MAX_AUTHENTICATIONTIMEOUT = 120;

		public const int REGISTERPEER_MIN_AUTHENTICATIONTIMEOUT = 40;

		public const int RESERVED01_API_LATEST = 1;

		public const int RESERVED02_API_LATEST = 1;

		public const int UNPROTECTMESSAGE_API_LATEST = 1;

		public const int UNREGISTERPEER_API_LATEST = 1;

		public AntiCheatClientInterface()
		{
		}

		public AntiCheatClientInterface(IntPtr innerHandle)
		{
		}

		public Result AddExternalIntegrityCatalog(ref AddExternalIntegrityCatalogOptions options)
		{
			return Result.Success;
		}

		public ulong AddNotifyClientIntegrityViolated(ref AddNotifyClientIntegrityViolatedOptions options, object clientData, OnClientIntegrityViolatedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyMessageToPeer(ref AddNotifyMessageToPeerOptions options, object clientData, OnMessageToPeerCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyMessageToServer(ref AddNotifyMessageToServerOptions options, object clientData, OnMessageToServerCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyPeerActionRequired(ref AddNotifyPeerActionRequiredOptions options, object clientData, OnPeerActionRequiredCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyPeerAuthStatusChanged(ref AddNotifyPeerAuthStatusChangedOptions options, object clientData, OnPeerAuthStatusChangedCallback notificationFn)
		{
			return 0uL;
		}

		public Result BeginSession(ref BeginSessionOptions options)
		{
			return Result.Success;
		}

		public Result EndSession(ref EndSessionOptions options)
		{
			return Result.Success;
		}

		public Result GetModuleBuildId(ref GetModuleBuildIdOptions options, out uint outModuleBuildId)
		{
			outModuleBuildId = default(uint);
			return Result.Success;
		}

		public Result GetProtectMessageOutputLength(ref GetProtectMessageOutputLengthOptions options, out uint outBufferSizeBytes)
		{
			outBufferSizeBytes = default(uint);
			return Result.Success;
		}

		public Result GetSystemRequirementStatus(ref GetSystemRequirementStatusOptions options, out AntiCheatClientSystemRequirementStatus outRequirementStatus, out Utf8String outReason)
		{
			outRequirementStatus = default(AntiCheatClientSystemRequirementStatus);
			outReason = null;
			return Result.Success;
		}

		public Result PollStatus(ref PollStatusOptions options, out AntiCheatClientViolationType outViolationType, out Utf8String outMessage)
		{
			outViolationType = default(AntiCheatClientViolationType);
			outMessage = null;
			return Result.Success;
		}

		public Result ProtectMessage(ref ProtectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
		{
			outBytesWritten = default(uint);
			return Result.Success;
		}

		public Result ReceiveMessageFromPeer(ref ReceiveMessageFromPeerOptions options)
		{
			return Result.Success;
		}

		public Result ReceiveMessageFromServer(ref ReceiveMessageFromServerOptions options)
		{
			return Result.Success;
		}

		public Result RegisterPeer(ref RegisterPeerOptions options)
		{
			return Result.Success;
		}

		public void RemoveNotifyClientIntegrityViolated(ulong notificationId)
		{
		}

		public void RemoveNotifyMessageToPeer(ulong notificationId)
		{
		}

		public void RemoveNotifyMessageToServer(ulong notificationId)
		{
		}

		public void RemoveNotifyPeerActionRequired(ulong notificationId)
		{
		}

		public void RemoveNotifyPeerAuthStatusChanged(ulong notificationId)
		{
		}

		public Result Reserved01(ref Reserved01Options options, out int outValue)
		{
			outValue = default(int);
			return Result.Success;
		}

		public Result Reserved02(ref Reserved02Options options)
		{
			return Result.Success;
		}

		public Result UnprotectMessage(ref UnprotectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
		{
			outBytesWritten = default(uint);
			return Result.Success;
		}

		public Result UnregisterPeer(ref UnregisterPeerOptions options)
		{
			return Result.Success;
		}
	}
}
