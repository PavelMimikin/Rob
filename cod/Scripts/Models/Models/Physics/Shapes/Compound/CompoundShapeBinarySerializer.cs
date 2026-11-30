using Framework.Core.BinaryStream;

namespace Models.Physics.Shapes.Compound
{
	public static class CompoundShapeBinarySerializer
	{
		public static void WriteCompoundShape(this IBinaryWriteStream stream0, CompoundShape value)
		{
		}

		public static bool TryReadCompoundShape(this IBinaryReadStream stream0, out CompoundShape value0)
		{
			value0 = null;
			return false;
		}
	}
}
