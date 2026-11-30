using System.Numerics;

namespace Models.Physics.Manifolds.Data.TestsInput
{
	public struct PlayerTerrainManifoldTestInput
	{
		public Vector3 Position1;

		public float Length1;

		public float Radius1;

		public byte SurfaceType1;

		public Vector3 TerrainPosition;

		public float TerrainSizeX;

		public float TerrainSizeZ;

		public int TerrainVerticesCountX;

		public int TerrainVerticesCountZ;

		public float[] TerrainHeightData;

		public byte[] TerrainSurfaceTypeData;
	}
}
