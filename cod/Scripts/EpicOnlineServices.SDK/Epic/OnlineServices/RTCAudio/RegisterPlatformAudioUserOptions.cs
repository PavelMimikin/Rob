using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct RegisterPlatformAudioUserOptions
	{
		public Utf8String UserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
