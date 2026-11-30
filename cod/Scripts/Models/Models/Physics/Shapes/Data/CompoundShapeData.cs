using System.Numerics;

namespace Models.Physics.Shapes.Data
{
	public struct CompoundShapeData
	{
		public int ItemsStartId;

		public int ItemsCount;

		public Vector3 LocalBoundingBoxCenter;

		public Vector3 LocalBoundingBoxSize;
	}
}
