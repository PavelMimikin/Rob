using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct ReceiveMessageFromServerOptions
	{
		public ArraySegment<byte> Data
		{
			[IsReadOnly]
			get;
			set; }
	}
}
