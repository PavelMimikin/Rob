using System;

namespace Steamworks
{
	public static class SteamRemotePlay
	{
		public static uint GetSessionCount()
		{
			return 0u;
		}

		public static RemotePlaySessionID_t GetSessionID(int iSessionIndex)
		{
			return default(RemotePlaySessionID_t);
		}

		public static CSteamID GetSessionSteamID(RemotePlaySessionID_t unSessionID)
		{
			return default(CSteamID);
		}

		public static string GetSessionClientName(RemotePlaySessionID_t unSessionID)
		{
			return null;
		}

		public static ESteamDeviceFormFactor GetSessionClientFormFactor(RemotePlaySessionID_t unSessionID)
		{
			return ESteamDeviceFormFactor.k_ESteamDeviceFormFactorUnknown;
		}

		public static bool BGetSessionClientResolution(RemotePlaySessionID_t unSessionID, out int pnResolutionX, out int pnResolutionY)
		{
			pnResolutionX = default(int);
			pnResolutionY = default(int);
			return false;
		}

		public static bool ShowRemotePlayTogetherUI()
		{
			return false;
		}

		public static bool BSendRemotePlayTogetherInvite(CSteamID steamIDFriend)
		{
			return false;
		}

		public static bool BEnableRemotePlayTogetherDirectInput()
		{
			return false;
		}

		public static void DisableRemotePlayTogetherDirectInput()
		{
		}

		public static uint GetInput(RemotePlayInput_t[] pInput, uint unMaxEvents)
		{
			return 0u;
		}

		public static void SetMouseVisibility(RemotePlaySessionID_t unSessionID, bool bVisible)
		{
		}

		public static void SetMousePosition(RemotePlaySessionID_t unSessionID, float flNormalizedX, float flNormalizedY)
		{
		}

		public static RemotePlayCursorID_t CreateMouseCursor(int nWidth, int nHeight, int nHotX, int nHotY, IntPtr pBGRA, int nPitch = 0)
		{
			return default(RemotePlayCursorID_t);
		}

		public static void SetMouseCursor(RemotePlaySessionID_t unSessionID, RemotePlayCursorID_t unCursorID)
		{
		}
	}
}
