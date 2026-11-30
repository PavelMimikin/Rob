using Framework.Core.BinaryStream;

namespace Models.Physics.Shapes.Compound
{
	public static class CompoundShapeBoxItemBinarySerializer
	{
		public static void WriteCompoundShapeBoxItem(this IBinaryWriteStream stream0, CompoundShapeBoxItem value)
		{
		}

		public static bool TryReadCompoundShapeBoxItem(this IBinaryReadStream stream0, out CompoundShapeBoxItem value0)
		{
			value0 = null;
			return false;
		}
	}
}
