using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct OnClientActionRequiredCallbackInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public IntPtr ClientHandle
		{
			[IsReadOnly]
			get;
			set; }

		public AntiCheatCommonClientAction ClientAction
		{
			[IsReadOnly]
			get;
			set; }

		public AntiCheatCommonClientActionReason ActionReasonCode
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ActionReasonDetailsString
		{
			[IsReadOnly]
			get;
			set; }

		public object GetClientData()
		{
			return null;
		}

		public Result? GetResultCode()
		{
			return null;
		}
	}
}
