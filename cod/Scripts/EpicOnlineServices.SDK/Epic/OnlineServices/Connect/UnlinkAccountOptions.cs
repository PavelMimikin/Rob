using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct UnlinkAccountOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
