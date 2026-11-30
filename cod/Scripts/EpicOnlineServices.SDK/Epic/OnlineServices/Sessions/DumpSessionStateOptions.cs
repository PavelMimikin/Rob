using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct DumpSessionStateOptions
	{
		public Utf8String SessionName
		{
			[IsReadOnly]
			get;
			set; }
	}
}
