using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Platform
{
	public struct RTCOptions
	{
		public IntPtr PlatformSpecificOptions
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
