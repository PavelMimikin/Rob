using Framework.Core.BinaryStream;

namespace Models.References.Helicopter.Settings
{
	public static class HelicopterReplicationConfigBinarySerializer
	{
		public static void WriteHelicopterReplicationConfig(this IBinaryWriteStream stream0, HelicopterReplicationConfig value)
		{
		}

		public static bool TryReadHelicopterReplicationConfig(this IBinaryReadStream stream0, out HelicopterReplicationConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
