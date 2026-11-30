using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct OnMessageToClientCallbackInfo : ICallbackInfo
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

		public ArraySegment<byte> MessageData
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
