using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites
{
	public struct SetCustomInviteOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Payload
		{
			[IsReadOnly]
			get;
			set; }
	}
}
