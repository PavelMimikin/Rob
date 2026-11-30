using Framework.Core.BinaryStream;

namespace Models.References.Vip
{
	public static class VipConfigBinarySerializer
	{
		public static void WriteVipConfig(this IBinaryWriteStream stream0, VipConfig value)
		{
		}

		public static bool TryReadVipConfig(this IBinaryReadStream stream0, out VipConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
