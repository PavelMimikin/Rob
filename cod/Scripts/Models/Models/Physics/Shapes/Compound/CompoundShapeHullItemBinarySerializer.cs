using Framework.Core.BinaryStream;

namespace Models.Physics.Shapes.Compound
{
	public static class CompoundShapeHullItemBinarySerializer
	{
		public static void WriteCompoundShapeHullItem(this IBinaryWriteStream stream0, CompoundShapeHullItem value)
		{
		}

		public static bool TryReadCompoundShapeHullItem(this IBinaryReadStream stream0, out CompoundShapeHullItem value0)
		{
			value0 = null;
			return false;
		}
	}
}
