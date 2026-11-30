using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public class EdEdgeFlagPoolDataPack : EdExtraPoolDataPack
	{
		[Key(0)]
		public int[] edgeIDs;

		[Key(1)]
		public EdgeFlag[] edgeFlags;

		public override Type GetPoolType()
		{
			return null;
		}

		public override void Serialize(EdExtraPool pool)
		{
		}

		public override void Deserialize(EdExtraPool pool)
		{
		}
	}
}
