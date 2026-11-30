using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionModificationSetHostAddressOptions
	{
		public Utf8String HostAddress
		{
			[IsReadOnly]
			get;
			set; }
	}
}
