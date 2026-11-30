using Framework.Core.BinaryStream;

namespace Models.Physics.Shapes.Compound
{
	public static class CompoundShapeRoundedBoxItemBinarySerializer
	{
		public static void WriteCompoundShapeRoundedBoxItem(this IBinaryWriteStream stream0, CompoundShapeRoundedBoxItem value)
		{
		}

		public static bool TryReadCompoundShapeRoundedBoxItem(this IBinaryReadStream stream0, out CompoundShapeRoundedBoxItem value0)
		{
			value0 = null;
			return false;
		}
	}
}
