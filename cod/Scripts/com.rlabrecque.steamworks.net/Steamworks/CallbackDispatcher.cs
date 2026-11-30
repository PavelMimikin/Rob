using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

namespace Steamworks
{
	public static class CallbackDispatcher
	{
		public delegate void SteamworksExceptionHandler(Exception e);

		public static SteamworksExceptionHandler ExceptionHandler;

		private static Dictionary<int, List<Callback>> m_registeredCallbacks;

		private static Dictionary<int, List<Callback>> m_registeredGameServerCallbacks;

		private static Dictionary<ulong, List<CallResult>> m_registeredCallResults;

		private static object m_sync;

		private static IntPtr m_pCallbackMsg;

		private static int m_initCount;

		public static bool IsInitialized
		{
			get
			{
				return false;
			}
		}

		private static void DefaultExceptionHandler(Exception e)
		{
		}

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		private static void InitOnPlayMode()
		{
		}

		internal static void Initialize()
		{
		}

		internal static void Shutdown()
		{
		}

		internal static void Register(Callback cb)
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void Register(SteamAPICall_t asyncCall, CallResult cr)
		{
		}

		internal static void Unregister(Callback cb)
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void Unregister(SteamAPICall_t asyncCall, CallResult cr)
		{
		}

		private static void UnregisterAll()
		{
		}

		internal static void RunFrame(bool isGameServer)
		{
		}
	}
}
