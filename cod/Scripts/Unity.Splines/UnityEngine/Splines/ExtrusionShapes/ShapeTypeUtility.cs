namespace UnityEngine.Splines.ExtrusionShapes
{
	internal static class ShapeTypeUtility
	{
		public static ShapeType GetShapeType(object obj)
		{
			return ShapeType.Circle;
		}

		public static IExtrudeShape CreateShape(ShapeType type)
		{
			return null;
		}
	}
}
