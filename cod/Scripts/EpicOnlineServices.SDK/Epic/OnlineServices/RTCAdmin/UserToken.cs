using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAdmin
{
	public struct UserToken
	{
		public ProductUserId ProductUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Token
		{
			[IsReadOnly]
			get;
			set; }
	}
}
