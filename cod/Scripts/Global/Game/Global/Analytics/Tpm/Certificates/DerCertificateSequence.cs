using System.Collections.Generic;

namespace Game.Global.Analytics.Tpm.Certificates
{
	public static class DerCertificateSequence
	{
		public static List<byte[]> Extract(IReadOnlyList<byte[]> segments)
		{
			return null;
		}

		private static byte[] Concatenate(IReadOnlyList<byte[]> segments, out List<int> boundaries)
		{
			boundaries = null;
			return null;
		}

		private static int FindNextBoundary(List<int> boundaries, int position)
		{
			return 0;
		}
	}
}
