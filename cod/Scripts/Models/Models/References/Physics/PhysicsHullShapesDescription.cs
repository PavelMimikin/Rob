using Models.Physics.Shapes.Data.Hull;
using References.Attributes;

namespace Models.References.Physics
{
	[BinarySerializable]
	public class PhysicsHullShapesDescription
	{
		private HullShapeData _hull;

		public ref HullShapeData Hull
		{
			get
			{
				throw null;
			}
		}

		public PhysicsHullShapesDescription(HullShapeData hull)
		{
		}
	}
}
