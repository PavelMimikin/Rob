using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence
{
	public struct PresenceModificationSetJoinInfoOptions
	{
		public Utf8String JoinInfo
		{
			[IsReadOnly]
			get;
			set; }
	}
}
