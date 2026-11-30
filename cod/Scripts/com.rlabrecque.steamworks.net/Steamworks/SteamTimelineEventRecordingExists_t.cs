using System.Runtime.InteropServices;

namespace Steamworks
{
	[StructLayout(LayoutKind.Sequential, Pack = 8, Size = 16)]
	[CallbackIdentity(6002)]
	public struct SteamTimelineEventRecordingExists_t
	{
		public const int k_iCallback = 6002;

		public ulong m_ulEventID;

		public bool m_bRecordingExists;
	}
}
