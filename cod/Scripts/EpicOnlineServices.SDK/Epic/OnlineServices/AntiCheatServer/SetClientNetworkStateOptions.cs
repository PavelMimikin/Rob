using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatServer
{
	public struct SetClientNetworkStateOptions
	{
		public IntPtr ClientHandle
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsNetworkActive
		{
			[IsReadOnly]
			get;
			set; }
	}
}
