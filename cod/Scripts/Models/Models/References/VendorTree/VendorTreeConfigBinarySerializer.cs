using Framework.Core.BinaryStream;

namespace Models.References.VendorTree
{
	public static class VendorTreeConfigBinarySerializer
	{
		public static void WriteVendorTreeConfig(this IBinaryWriteStream stream0, VendorTreeConfig value)
		{
		}

		public static bool TryReadVendorTreeConfig(this IBinaryReadStream stream0, out VendorTreeConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
