using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionModificationSetBucketIdOptions
	{
		public Utf8String BucketId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
