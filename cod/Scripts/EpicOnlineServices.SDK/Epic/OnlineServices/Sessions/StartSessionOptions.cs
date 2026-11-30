using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct StartSessionOptions
	{
		public Utf8String SessionName
		{
			[IsReadOnly]
			get;
			set; }
	}
}
