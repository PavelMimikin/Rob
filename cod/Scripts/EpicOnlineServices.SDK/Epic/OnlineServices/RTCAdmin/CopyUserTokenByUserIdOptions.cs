using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAdmin
{
	public struct CopyUserTokenByUserIdOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint QueryId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
