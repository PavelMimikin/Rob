using Framework.Core.BinaryStream;

namespace Models.Models.RealmsListSerializer
{
	public static class RealmsListReadSerializer
	{
		public static bool TryRead(byte[] bytes, ref RegionRealmsListItem[] realms, out int realmsCount)
		{
			realmsCount = default(int);
			return false;
		}

		private static bool TryReadRealm(IBinaryReadStream stream, ref RegionRealmsListItem realm)
		{
			return false;
		}
	}
}
