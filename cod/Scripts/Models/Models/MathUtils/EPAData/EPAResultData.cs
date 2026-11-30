using Unity.Collections;

namespace Models.MathUtils.EPAData
{
	public struct EPAResultData
	{
		public float FaceNormalX;

		public float FaceNormalY;

		public float FaceNormalZ;

		public float FaceDistance;

		public NativeArray<EPAPolytopeVertex> FaceVertices;

		public void Dispose()
		{
		}
	}
}
