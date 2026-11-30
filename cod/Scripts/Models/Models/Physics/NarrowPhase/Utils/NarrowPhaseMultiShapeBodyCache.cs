using System.Numerics;
using Models.MathUtils;
using Models.Physics.Types;

namespace Models.Physics.NarrowPhase.Utils
{
	public struct NarrowPhaseMultiShapeBodyCache
	{
		public ShapeType ShapeType;

		public int ShapeId;

		public Vector3 ShapePosition;

		public Quaternion ShapeOrientation;

		public AABB AABB;
	}
}
