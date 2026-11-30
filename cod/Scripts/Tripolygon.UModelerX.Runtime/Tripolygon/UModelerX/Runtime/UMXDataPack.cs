using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime
{
	[MessagePackObject(false)]
	public struct UMXDataPack
	{
		[Key(0)]
		public UModelerXEditableMeshDataPack modelerXEditableMeshDataPack;

		public void Serialize(UModelerXEditableMesh modelerMesh)
		{
		}

		public void Deserialize(ref UModelerXEditableMesh modelerMesh)
		{
		}
	}
}
