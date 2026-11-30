using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct UModelerXEditableMeshDataPack : Tripolygon.UModelerX.Runtime.UModelerXEditableMeshDataPack
	{
		[Key(0)]
		public SourceMeshDataPack sourceMesh;

		[Key(1)]
		public UMXModifierDataPack[] modifiers;

		[Key(2)]
		public int modifiersCurrentIndex;

		[Key(3)]
		public TexturePaintDataPack[] texturepaintdata;

		[Key(4)]
		public int materialIndex;

		[Key(5)]
		public UnityMaterialObjectLink[] materials;

		[Key(6)]
		public UModelerXEditableMeshOptionDataPack options;

		[Key(7)]
		public UModelerXHotspotObjectLink hotspotObjectLink;

		public void Serialize(UModelerXEditableMesh modelerMesh)
		{
		}

		public void Deserialize(ref UModelerXEditableMesh modelerMesh)
		{
		}
	}
}
