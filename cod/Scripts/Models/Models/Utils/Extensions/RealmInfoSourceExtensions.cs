using Framework.Core.BinaryStream;
using Models.Models.RealmInfoSource;

namespace Models.Utils.Extensions
{
	public static class RealmInfoSourceExtensions
	{
		public static void WriteRealmInfoSource(this IBinaryWriteStream stream, RealmInfoSource value)
		{
		}

		public static bool TryReadRealmInfoSource(this IBinaryReadStream stream, out RealmInfoSource value)
		{
			value = default(RealmInfoSource);
			return false;
		}
	}
}
