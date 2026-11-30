using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct RegisterPlatformUserOptions
	{
		public Utf8String PlatformUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
