using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct UnregisterPlatformAudioUserOptions
	{
		public Utf8String UserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
