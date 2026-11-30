using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Platform
{
	public struct WindowsRTCOptionsPlatformSpecificOptions
	{
		public Utf8String XAudio29DllPath
		{
			[IsReadOnly]
			get;
			set; }
	}
}
