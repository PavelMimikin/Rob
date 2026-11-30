using System.Numerics;

namespace Models.Physics.Shapes.Data
{
	public struct TerrainShapeData
	{
		public float SizeX;

		public float SizeZ;

		public int VerticesCountX;

		public int VerticesCountZ;

		public float Thickness;

		public float[] HeightData;

		public float[] SpatialTreeData;

		public byte[] SurfaceTypeData;

		public float[] EdgeAnglesData;

		public float Restitution;

		public float Friction;

		public Vector3 AABBOffsetMin;

		public Vector3 AABBOffsetMax;

		public byte[] RuntimeSurfaceTypeData;
	}
}
