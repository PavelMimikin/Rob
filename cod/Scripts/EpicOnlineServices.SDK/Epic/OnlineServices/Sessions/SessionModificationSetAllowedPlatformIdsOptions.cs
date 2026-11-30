using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionModificationSetAllowedPlatformIdsOptions
	{
		public uint[] AllowedPlatformIds
		{
			[IsReadOnly]
			get;
			set; }
	}
}
