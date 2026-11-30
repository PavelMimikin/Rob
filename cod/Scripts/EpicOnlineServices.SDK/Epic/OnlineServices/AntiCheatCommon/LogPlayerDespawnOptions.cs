using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogPlayerDespawnOptions
	{
		public IntPtr DespawnedPlayerHandle
		{
			[IsReadOnly]
			get;
			set; }
	}
}
