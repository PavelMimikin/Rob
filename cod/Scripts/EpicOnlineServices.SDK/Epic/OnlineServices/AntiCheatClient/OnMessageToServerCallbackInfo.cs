using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct OnMessageToServerCallbackInfo : ICallbackInfo
	{
		public object ClientData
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
