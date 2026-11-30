using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct UModelerXHotspotObjectLink
	{
		[Key(0)]
		public UnityObjectLink hotspotObjectLink;

		public void Serialize(UModelerXHotspot materialObject)
		{
		}

		public void Deserialize(out UModelerXHotspot materialObject)
		{
			materialObject = null;
		}
	}
}
