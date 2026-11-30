using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct SourceMeshDataPack
	{
		[Key(0)]
		public EdMeshDataPack edMesh;

		[Key(1)]
		public string lastOperatedBuildVersion;

		[Key(2)]
		public bool enableRiggingData;

		[Key(3)]
		public RiggingDataPack riggingData;

		public void Serialize(SourceMesh sourceMesh)
		{
		}

		internal void Deserialize(SourceMesh sourceMesh)
		{
		}
	}
}
