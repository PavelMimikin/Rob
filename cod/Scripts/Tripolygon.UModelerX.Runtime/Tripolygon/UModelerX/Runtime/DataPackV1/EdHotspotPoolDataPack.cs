using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public class EdHotspotPoolDataPack : EdExtraPoolDataPack
	{
		[Key(0)]
		public int[] faceIDs;

		[Key(1)]
		public byte[] hotspotChannelData;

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
