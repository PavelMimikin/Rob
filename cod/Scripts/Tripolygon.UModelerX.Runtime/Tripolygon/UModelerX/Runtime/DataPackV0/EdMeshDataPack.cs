using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct EdMeshDataPack
	{
		[Key(0)]
		public EdVertexPoolDataPack vertexPool;

		[Key(1)]
		public EdEdgePoolDataPack edgePool;

		[Key(2)]
		public EdLoopPoolDataPack loopPool;

		[Key(3)]
		public EdFacePoolDataPack facePool;

		[Key(4)]
		public EdFaceHolePoolDataPack faceHolePool;

		[Key(5)]
		public EdUVPoolDataPack uvPool;

		[Key(6)]
		public EdNormalPoolDataPack normalPool;

		[Key(7)]
		public string buildVersion;

		public void Serialize(EdMesh edMesh)
		{
		}

		internal void Deserialize(EdMesh edMesh)
		{
		}
	}
}
