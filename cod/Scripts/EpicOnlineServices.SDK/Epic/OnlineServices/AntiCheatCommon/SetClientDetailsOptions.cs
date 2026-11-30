using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct SetClientDetailsOptions
	{
		public IntPtr ClientHandle
		{
			[IsReadOnly]
			get;
			set; }

		public AntiCheatCommonClientFlags ClientFlags
		{
			[IsReadOnly]
			get;
			set; }

		public AntiCheatCommonClientInput ClientInputMethod
		{
			[IsReadOnly]
			get;
			set; }
	}
}
