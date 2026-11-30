using System.Runtime.InteropServices;

namespace Steamworks
{
	[StructLayout(LayoutKind.Sequential, Pack = 8, Size = 88)]
	[CallbackIdentity(6001)]
	public struct SteamTimelineGamePhaseRecordingExists_t
	{
		public const int k_iCallback = 6001;

		private byte[] m_rgchPhaseID_;

		public ulong m_ulRecordingMS;

		public ulong m_ulLongestClipMS;

		public uint m_unClipCount;

		public uint m_unScreenshotCount;

		public string m_rgchPhaseID
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}
