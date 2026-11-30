using System.Runtime.InteropServices;

namespace Steamworks
{
	[StructLayout(LayoutKind.Sequential, Pack = 8, Size = 20)]
	public struct RemotePlayInputMouseMotion_t
	{
		public bool m_bAbsolute;

		public float m_flNormalizedX;

		public float m_flNormalizedY;

		public int m_nDeltaX;

		public int m_nDeltaY;
	}
}
