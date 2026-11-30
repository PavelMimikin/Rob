using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AOT;

namespace Steamworks
{
	public class ISteamMatchmakingPingResponse
	{
		public delegate void ServerResponded(gameserveritem_t server);

		public delegate void ServerFailedToRespond();

		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		private delegate void InternalServerResponded(IntPtr thisptr, gameserveritem_t server);

		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		private delegate void InternalServerFailedToRespond(IntPtr thisptr);

		[StructLayout(LayoutKind.Sequential)]
		private class VTable
		{
			[NonSerialized]
			public InternalServerResponded m_VTServerResponded;

			[NonSerialized]
			public InternalServerFailedToRespond m_VTServerFailedToRespond;
		}

		private VTable m_VTable;

		private IntPtr m_pVTable;

		private GCHandle m_pGCHandle;

		private IntPtr m_pInstance;

		private ServerResponded m_ServerResponded;

		private ServerFailedToRespond m_ServerFailedToRespond;

		private static readonly Dictionary<IntPtr, ISteamMatchmakingPingResponse> m_Instances;

		public ISteamMatchmakingPingResponse(ServerResponded onServerResponded, ServerFailedToRespond onServerFailedToRespond)
		{
		}

		~ISteamMatchmakingPingResponse()
		{
		}

		[MonoPInvokeCallback(typeof(InternalServerResponded))]
		private static void InternalOnServerResponded(IntPtr thisptr, gameserveritem_t server)
		{
		}

		[MonoPInvokeCallback(typeof(InternalServerFailedToRespond))]
		private static void InternalOnServerFailedToRespond(IntPtr thisptr)
		{
		}

		public static explicit operator IntPtr(ISteamMatchmakingPingResponse that)
		{
			return (IntPtr)0;
		}
	}
}
