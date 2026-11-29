using References.Attributes;

namespace Models.Physics.Shapes.Compound;

[BinarySerializable]
public class CompoundShape
{
	public CompoundShapeBoxItem[] Boxes;

	public CompoundShapeRoundedBoxItem[] RoundedBoxes;

	public CompoundShapeHullItem[] Hulls;

	public int BoxCount => 0;

	public int RoundedBoxCount => 0;

	public int HullCount => 0;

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
