using Tripolygon.UModelerX.Runtime.DataPackV0;
using Tripolygon.UModelerX.Runtime.DataPackV1;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime
{
	[Union(0, typeof(Tripolygon.UModelerX.Runtime.DataPackV0.UModelerXEditableMeshDataPack))]
	[Union(1, typeof(Tripolygon.UModelerX.Runtime.DataPackV1.UModelerXEditableMeshDataPack))]
	public interface UModelerXEditableMeshDataPack
	{
		void Deserialize(ref UModelerXEditableMesh modelerMesh);

		void Serialize(UModelerXEditableMesh modelerMesh);
	}
}
