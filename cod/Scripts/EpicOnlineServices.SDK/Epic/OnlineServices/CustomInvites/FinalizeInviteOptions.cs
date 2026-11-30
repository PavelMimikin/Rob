using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites
{
	public struct FinalizeInviteOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String CustomInviteId
		{
			[IsReadOnly]
			get;
			set; }

		public Result ProcessingResult
		{
			[IsReadOnly]
			get;
			set; }
	}
}
