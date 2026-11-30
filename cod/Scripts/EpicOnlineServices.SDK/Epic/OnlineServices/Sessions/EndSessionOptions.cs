using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct EndSessionOptions
	{
		public Utf8String SessionName
		{
			[IsReadOnly]
			get;
			set; }
	}
}
