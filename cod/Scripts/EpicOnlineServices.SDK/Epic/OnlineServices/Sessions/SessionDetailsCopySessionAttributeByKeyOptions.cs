using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionDetailsCopySessionAttributeByKeyOptions
	{
		public Utf8String AttrKey
		{
			[IsReadOnly]
			get;
			set; }
	}
}
