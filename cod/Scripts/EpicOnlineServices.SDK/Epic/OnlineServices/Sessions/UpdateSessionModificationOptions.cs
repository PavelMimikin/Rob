using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct UpdateSessionModificationOptions
	{
		public Utf8String SessionName
		{
			[IsReadOnly]
			get;
			set; }
	}
}
