using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatServer
{
	public struct UnregisterClientOptions
	{
		public IntPtr ClientHandle
		{
			[IsReadOnly]
			get;
			set; }
	}
}
