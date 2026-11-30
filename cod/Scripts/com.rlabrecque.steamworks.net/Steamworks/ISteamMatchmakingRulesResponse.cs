using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AOT;

namespace Steamworks
{
	public class ISteamMatchmakingRulesResponse
	{
		public delegate void RulesResponded(string pchRule, string pchValue);

		public delegate void RulesFailedToRespond();

		public delegate void RulesRefreshComplete();

		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		public delegate void InternalRulesResponded(IntPtr thisptr, IntPtr pchRule, IntPtr pchValue);

		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		public delegate void InternalRulesFailedToRespond(IntPtr thisptr);

		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		public delegate void InternalRulesRefreshComplete(IntPtr thisptr);

		[StructLayout(LayoutKind.Sequential)]
		private class VTable
		{
			[NonSerialized]
			public InternalRulesResponded m_VTRulesResponded;

			[NonSerialized]
			public InternalRulesFailedToRespond m_VTRulesFailedToRespond;

			[NonSerialized]
			public InternalRulesRefreshComplete m_VTRulesRefreshComplete;
		}

		private VTable m_VTable;

		private IntPtr m_pVTable;

		private GCHandle m_pGCHandle;

		private IntPtr m_pInstance;

		private RulesResponded m_RulesResponded;

		private RulesFailedToRespond m_RulesFailedToRespond;

		private RulesRefreshComplete m_RulesRefreshComplete;

		private static readonly Dictionary<IntPtr, ISteamMatchmakingRulesResponse> m_Instances;

		public ISteamMatchmakingRulesResponse(RulesResponded onRulesResponded, RulesFailedToRespond onRulesFailedToRespond, RulesRefreshComplete onRulesRefreshComplete)
		{
		}

		~ISteamMatchmakingRulesResponse()
		{
		}

		[MonoPInvokeCallback(typeof(InternalRulesResponded))]
		private static void InternalOnRulesResponded(IntPtr thisptr, IntPtr pchRule, IntPtr pchValue)
		{
		}

		[MonoPInvokeCallback(typeof(InternalRulesFailedToRespond))]
		private static void InternalOnRulesFailedToRespond(IntPtr thisptr)
		{
		}

		[MonoPInvokeCallback(typeof(InternalRulesRefreshComplete))]
		private static void InternalOnRulesRefreshComplete(IntPtr thisptr)
		{
		}

		public static explicit operator IntPtr(ISteamMatchmakingRulesResponse that)
		{
			return (IntPtr)0;
		}
	}
}
