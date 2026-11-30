using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct CopyIdTokenOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
