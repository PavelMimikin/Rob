using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Stats
{
	public struct CopyStatByNameOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Name
		{
			[IsReadOnly]
			get;
			set; }
	}
}
