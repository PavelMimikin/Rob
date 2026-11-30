using System.Numerics;

namespace Models.Physics.SphereCastTests.Data
{
	public class TerrainSphereCastTestResult
	{
		public int ContactsCount;

		public int[] ContactTriangleIndexA;

		public int[] ContactTriangleIndexB;

		public int[] ContactTriangleIndexC;

		public Vector3[] ContactPosition;

		public Vector3[] ContactNormal;

		public float[] ContactDistance;

		public TerrainSphereCastTestResult(int capacity = 8)
		{
		}
	}
}
