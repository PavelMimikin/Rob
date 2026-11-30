using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer
{
	public sealed class AntiCheatServerInterface : Handle
	{
		public const int ADDNOTIFYCLIENTACTIONREQUIRED_API_LATEST = 1;

		public const int ADDNOTIFYCLIENTAUTHSTATUSCHANGED_API_LATEST = 1;

		public const int ADDNOTIFYMESSAGETOCLIENT_API_LATEST = 1;

		public const int BEGINSESSION_API_LATEST = 3;

		public const int BEGINSESSION_MAX_REGISTERTIMEOUT = 120;

		public const int BEGINSESSION_MIN_REGISTERTIMEOUT = 10;

		public const int ENDSESSION_API_LATEST = 1;

		public const int GETPROTECTMESSAGEOUTPUTLENGTH_API_LATEST = 1;

		public const int ONMESSAGETOCLIENTCALLBACK_MAX_MESSAGE_SIZE = 512;

		public const int PROTECTMESSAGE_API_LATEST = 1;

		public const int RECEIVEMESSAGEFROMCLIENT_API_LATEST = 1;

		public const int REGISTERCLIENT_API_LATEST = 4;

		public const int SETCLIENTNETWORKSTATE_API_LATEST = 1;

		public const int UNPROTECTMESSAGE_API_LATEST = 1;

		public const int UNREGISTERCLIENT_API_LATEST = 1;

		public AntiCheatServerInterface()
		{
		}

		public AntiCheatServerInterface(IntPtr innerHandle)
		{
		}

		public ulong AddNotifyClientActionRequired(ref AddNotifyClientActionRequiredOptions options, object clientData, OnClientActionRequiredCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyClientAuthStatusChanged(ref AddNotifyClientAuthStatusChangedOptions options, object clientData, OnClientAuthStatusChangedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyMessageToClient(ref AddNotifyMessageToClientOptions options, object clientData, OnMessageToClientCallback notificationFn)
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

		public Result GetProtectMessageOutputLength(ref GetProtectMessageOutputLengthOptions options, out uint outBufferSizeBytes)
		{
			outBufferSizeBytes = default(uint);
			return Result.Success;
		}

		public Result LogEvent(ref LogEventOptions options)
		{
			return Result.Success;
		}

		public Result LogGameRoundEnd(ref LogGameRoundEndOptions options)
		{
			return Result.Success;
		}

		public Result LogGameRoundStart(ref LogGameRoundStartOptions options)
		{
			return Result.Success;
		}

		public Result LogPlayerDespawn(ref LogPlayerDespawnOptions options)
		{
			return Result.Success;
		}

		public Result LogPlayerRevive(ref LogPlayerReviveOptions options)
		{
			return Result.Success;
		}

		public Result LogPlayerSpawn(ref LogPlayerSpawnOptions options)
		{
			return Result.Success;
		}

		public Result LogPlayerTakeDamage(ref LogPlayerTakeDamageOptions options)
		{
			return Result.Success;
		}

		public Result LogPlayerTick(ref LogPlayerTickOptions options)
		{
			return Result.Success;
		}

		public Result LogPlayerUseAbility(ref LogPlayerUseAbilityOptions options)
		{
			return Result.Success;
		}

		public Result LogPlayerUseWeapon(ref LogPlayerUseWeaponOptions options)
		{
			return Result.Success;
		}

		public Result ProtectMessage(ref ProtectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
		{
			outBytesWritten = default(uint);
			return Result.Success;
		}

		public Result ReceiveMessageFromClient(ref ReceiveMessageFromClientOptions options)
		{
			return Result.Success;
		}

		public Result RegisterClient(ref RegisterClientOptions options)
		{
			return Result.Success;
		}

		public Result RegisterEvent(ref RegisterEventOptions options)
		{
			return Result.Success;
		}

		public void RemoveNotifyClientActionRequired(ulong notificationId)
		{
		}

		public void RemoveNotifyClientAuthStatusChanged(ulong notificationId)
		{
		}

		public void RemoveNotifyMessageToClient(ulong notificationId)
		{
		}

		public Result SetClientDetails(ref SetClientDetailsOptions options)
		{
			return Result.Success;
		}

		public Result SetClientNetworkState(ref SetClientNetworkStateOptions options)
		{
			return Result.Success;
		}

		public Result SetGameSessionId(ref SetGameSessionIdOptions options)
		{
			return Result.Success;
		}

		public Result UnprotectMessage(ref UnprotectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
		{
			outBytesWritten = default(uint);
			return Result.Success;
		}

		public Result UnregisterClient(ref UnregisterClientOptions options)
		{
			return Result.Success;
		}
	}
}
