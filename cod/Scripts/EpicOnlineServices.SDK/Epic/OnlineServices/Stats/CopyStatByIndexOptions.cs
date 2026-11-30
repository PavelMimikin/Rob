using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Stats
{
	public struct CopyStatByIndexOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint StatIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
