using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogPlayerReviveOptions
	{
		public IntPtr RevivedPlayerHandle
		{
			[IsReadOnly]
			get;
			set; }

		public IntPtr ReviverPlayerHandle
		{
			[IsReadOnly]
			get;
			set; }
	}
}
