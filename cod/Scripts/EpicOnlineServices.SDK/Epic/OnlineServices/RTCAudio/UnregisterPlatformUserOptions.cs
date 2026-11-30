using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct UnregisterPlatformUserOptions
	{
		public Utf8String PlatformUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
