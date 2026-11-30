using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Platform
{
	public struct WindowsRTCOptions
	{
		public WindowsRTCOptionsPlatformSpecificOptions? PlatformSpecificOptions
		{
			[IsReadOnly]
			get;
			set; }

		public RTCBackgroundMode BackgroundMode
		{
			[IsReadOnly]
			get;
			set; }

		public IntPtr Reserved
		{
			[IsReadOnly]
			get;
			set; }
	}
}
