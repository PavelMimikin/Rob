using Framework.Core.BinaryStream;

namespace Models.References.Robber
{
	public static class BecomeRobberConfigBinarySerializer
	{
		public static void WriteBecomeRobberConfig(this IBinaryWriteStream stream0, BecomeRobberConfig value)
		{
		}

		public static bool TryReadBecomeRobberConfig(this IBinaryReadStream stream0, out BecomeRobberConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
