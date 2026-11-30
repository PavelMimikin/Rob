using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites
{
	public struct SendRequestToJoinOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
