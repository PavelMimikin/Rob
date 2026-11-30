using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[Union(0, typeof(EdEdgeFlagPoolDataPack))]
	[Union(1, typeof(EdFaceColorPoolDataPack))]
	[Union(2, typeof(EdCustomNormalPoolDataPack))]
	[Union(3, typeof(EdFaceUVParamPoolDataPack))]
	[Union(4, typeof(EdFaceTriangulationHintPoolDataPack))]
	[Union(5, typeof(EdHotspotPoolDataPack))]
	[MessagePackObject(false)]
	public abstract class EdExtraPoolDataPack
	{
		public abstract Type GetPoolType();

		public abstract void Serialize(EdExtraPool pool);

		public abstract void Deserialize(EdExtraPool pool);
	}
}
