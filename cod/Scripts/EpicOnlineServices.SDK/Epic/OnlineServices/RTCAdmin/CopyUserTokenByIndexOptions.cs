using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAdmin
{
	public struct CopyUserTokenByIndexOptions
	{
		public uint UserTokenIndex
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
