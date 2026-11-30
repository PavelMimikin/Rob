using References.Attributes;

namespace Models.Physics.Shapes.Compound
{
	[BinarySerializable]
	public class CompoundShape
	{
		public CompoundShapeBoxItem[] Boxes;

		public CompoundShapeRoundedBoxItem[] RoundedBoxes;

		public CompoundShapeHullItem[] Hulls;

		public int BoxCount
		{
			get
			{
				return 0;
			}
		}

		public int RoundedBoxCount
		{
			get
			{
				return 0;
			}
		}

		public int HullCount
		{
			get
			{
				return 0;
			}
		}

		public CompoundShape(CompoundShapeBoxItem[] boxes, CompoundShapeRoundedBoxItem[] roundedBoxes, CompoundShapeHullItem[] hulls)
		{
		}

		public CompoundShapeBoxItem GetBox(int index)
		{
			return null;
		}

		public CompoundShapeRoundedBoxItem GetRoundedBox(int index)
		{
			return null;
		}

		public CompoundShapeHullItem GetHull(int index)
		{
			return null;
		}
	}
}
