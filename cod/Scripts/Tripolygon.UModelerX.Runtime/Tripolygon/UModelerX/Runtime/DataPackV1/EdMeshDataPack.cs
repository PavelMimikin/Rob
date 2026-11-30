using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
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

		[Key(7)]
		public string buildVersion;

		[Key(8)]
		public EdExtraPoolDataPack[] extraPool;

		public void Serialize(EdMesh edMesh)
		{
		}

		internal void Deserialize(EdMesh edMesh, UModelerXEditableMesh editableMesh)
		{
		}
	}
}
