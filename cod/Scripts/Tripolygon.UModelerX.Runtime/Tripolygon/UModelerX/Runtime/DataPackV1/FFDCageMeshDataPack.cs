using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct FFDCageMeshDataPack
	{
		[Key(0)]
		public EdMeshDataPack edMesh;

		public void Serialize(FFDCageMesh cageMesh)
		{
		}

		public void Deserialize(FFDCageMesh cageMesh)
		{
		}
	}
}
