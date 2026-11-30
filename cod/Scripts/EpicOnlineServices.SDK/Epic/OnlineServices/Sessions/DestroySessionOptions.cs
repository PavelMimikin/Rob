using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct DestroySessionOptions
	{
		public Utf8String SessionName
		{
			[IsReadOnly]
			get;
			set; }
	}
}
