using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public class EdFaceUVParamPoolDataPack : EdExtraPoolDataPack
	{
		[Key(0)]
		public EdFaceUVParamDataPack[] faceUVParams;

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
