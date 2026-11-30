using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct CopyActiveSessionHandleOptions
	{
		public Utf8String SessionName
		{
			[IsReadOnly]
			get;
			set; }
	}
}
