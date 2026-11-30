using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct UnregisterPeerOptions
	{
		public IntPtr PeerHandle
		{
			[IsReadOnly]
			get;
			set; }
	}
}
