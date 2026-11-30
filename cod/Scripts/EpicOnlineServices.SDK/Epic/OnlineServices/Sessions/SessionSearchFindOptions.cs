using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionSearchFindOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
