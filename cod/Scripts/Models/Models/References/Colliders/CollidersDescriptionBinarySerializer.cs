using Framework.Core.BinaryStream;

namespace Models.References.Colliders
{
	public static class CollidersDescriptionBinarySerializer
	{
		public static void WriteCollidersDescription(this IBinaryWriteStream stream0, CollidersDescription value)
		{
		}

		public static bool TryReadCollidersDescription(this IBinaryReadStream stream0, out CollidersDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
