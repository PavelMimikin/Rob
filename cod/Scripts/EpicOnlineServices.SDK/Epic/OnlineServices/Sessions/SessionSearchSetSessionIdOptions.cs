using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionSearchSetSessionIdOptions
	{
		public Utf8String SessionId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
