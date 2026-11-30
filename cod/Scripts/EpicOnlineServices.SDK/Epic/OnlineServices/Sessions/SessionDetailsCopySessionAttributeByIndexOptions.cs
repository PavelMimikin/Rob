using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionDetailsCopySessionAttributeByIndexOptions
	{
		public uint AttrIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
